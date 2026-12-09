using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RhinoVSBridge
{
    internal enum RhinoVersion
    {
        Unknown = 0,
        Rhino8 = 8,
        Rhino9 = 9
    }

    internal static class RhinoVersionDetector
    {
        private static readonly Regex RhinoVersionPattern = new Regex(
            @"(?:Rhino(?:ceros)?)[\s._-]*(8|9)(?:\D|$)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        public static RhinoVersion Detect(string? executablePath, string? productName = null,
            string? fileVersion = null)
        {
            var version = ParseMajor(fileVersion);
            if (version != RhinoVersion.Unknown) return version;

            var text = (executablePath ?? string.Empty) + " " + (productName ?? string.Empty);
            var match = RhinoVersionPattern.Match(text);
            if (!match.Success) return RhinoVersion.Unknown;
            return match.Groups[1].Value == "9" ? RhinoVersion.Rhino9 : RhinoVersion.Rhino8;
        }

        private static RhinoVersion ParseMajor(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return RhinoVersion.Unknown;
            var parts = value!.Split('.');
            var major = parts.FirstOrDefault() ?? string.Empty;
            return major == "9" ? RhinoVersion.Rhino9 : major == "8" ? RhinoVersion.Rhino8 : RhinoVersion.Unknown;
        }
    }

    internal sealed class RhinoEnvironment
    {
        public RhinoInstance Instance { get; }
        public RhinoVersion Version { get; }
        public string? ProcessPath { get; }
        public string CliPath { get; }
        public string PythonRoot { get; }
        public IReadOnlyList<string> IntelliSensePaths { get; }

        public RhinoEnvironment(RhinoInstance instance, RhinoVersion version, string? processPath,
            string cliPath, string pythonRoot, IReadOnlyList<string> intelliSensePaths)
        {
            Instance = instance ?? throw new ArgumentNullException(nameof(instance));
            Version = version;
            ProcessPath = processPath;
            CliPath = cliPath ?? throw new ArgumentNullException(nameof(cliPath));
            PythonRoot = pythonRoot ?? throw new ArgumentNullException(nameof(pythonRoot));
            IntelliSensePaths = intelliSensePaths ?? throw new ArgumentNullException(nameof(intelliSensePaths));
        }

        public override string ToString()
        {
            var label = Version == RhinoVersion.Unknown ? "Unknown" : ((int)Version).ToString();
            return Instance + " — Rhino " + label + " — CLI " + CliPath + " — Python " + PythonRoot;
        }
    }

    internal static class RhinoEnvironmentResolver
    {
        internal static string? GetSelectedPipeId(object? selectedItem)
        {
            return (selectedItem as RhinoEnvironment)?.Instance.PipeId;
        }

        public static async Task<IReadOnlyList<RhinoEnvironment>> DiscoverAsync(RhinoCli currentCli)
        {
            if (currentCli == null) throw new ArgumentNullException(nameof(currentCli));
            var executables = RhinoCli.DiscoverInstalledExecutables().ToList();
            if (!executables.Contains(currentCli.Executable, StringComparer.OrdinalIgnoreCase))
                executables.Add(currentCli.Executable);

            var found = new Dictionary<string, RhinoInstance>(StringComparer.OrdinalIgnoreCase);
            foreach (var executable in executables)
            {
                try
                {
                    foreach (var instance in await new RhinoCli(executable).ListInstancesAsync().ConfigureAwait(false))
                    {
                        if (!found.ContainsKey(instance.PipeId)) found.Add(instance.PipeId, instance);
                    }
                }
                catch
                {
                    // A missing or incompatible CLI must not hide instances found by another installation.
                }
            }

            return found.Values
                .Select(instance => Resolve(instance, currentCli.Executable))
                .OrderBy(environment => environment.Instance.PipeId, StringComparer.Ordinal)
                .ToList();
        }

        internal static RhinoEnvironment Resolve(RhinoInstance instance, string fallbackCli,
            Func<int, string?>? processPathProvider = null,
            IEnumerable<string>? cliCandidates = null)
        {
            var processPath = (processPathProvider ?? GetProcessPath)(instance.ProcessId);
            string? productName = null;
            string? fileVersion = null;
            if (!string.IsNullOrWhiteSpace(processPath))
            {
                try
                {
                    var fileInfo = FileVersionInfo.GetVersionInfo(processPath);
                    productName = fileInfo.ProductName;
                    fileVersion = fileInfo.FileVersion;
                }
                catch (Exception ex) when (ex is FileNotFoundException || ex is ArgumentException ||
                                           ex is FileLoadException || ex is NotSupportedException)
                {
                    // The executable path is still useful when version metadata is unavailable.
                }
            }
            var version = RhinoVersionDetector.Detect(processPath, productName, fileVersion);
            var cli = FindCli(version, cliCandidates) ?? fallbackCli;
            var pythonRoot = IntelliSensePaths.GetPythonRoot(version);
            return new RhinoEnvironment(instance, version, processPath, cli, pythonRoot,
                IntelliSensePaths.Discover(pythonRoot));
        }

        internal static string? FindCli(RhinoVersion version, IEnumerable<string>? candidates = null)
        {
            if (version == RhinoVersion.Unknown) return null;
            var paths = (candidates ?? RhinoCli.DiscoverInstalledExecutables())
                .Where(File.Exists)
                .Distinct(StringComparer.OrdinalIgnoreCase);
            return paths.FirstOrDefault(path => RhinoVersionDetector.Detect(path) == version);
        }

        private static string? GetProcessPath(int processId)
        {
            try { return Process.GetProcessById(processId).MainModule?.FileName; }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException ||
                                       ex is System.ComponentModel.Win32Exception || ex is NotSupportedException)
            { return null; }
        }
    }
}
