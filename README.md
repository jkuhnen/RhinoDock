<img src="assets/branding/rhino-dock-icon.svg" alt="Rhino Dock symbol" width="100" />

# Rhino Dock

**Python Development for Rhino 8 and Rhino 9 in Visual Studio**

Rhino Dock connects **full Microsoft Visual Studio 2026** to Rhino 8 and Rhino 9 for editing and running Rhino Python 3 scripts. It detects the running Rhino version, selects the matching RhinoCode CLI, configures Python 3.9/3.13 project IntelliSense paths, and supports instance selection and switching. It also provides live output, cancellation, execution recovery, and navigation from Python runtime errors to the corresponding source line.

> Rhino Dock is for Microsoft Visual Studio, not Visual Studio Code (VS Code).

> **Rename notice:** Rhino Dock was formerly known as **Rhino VS Bridge**. Historical v0.4.0 installers retain their original name and UI labels.

The latest stable release is **[v0.5.5](https://github.com/jkuhnen/RhinoDock/releases/tag/v0.5.5)**. Rhino Dock is also available in the [Visual Studio Marketplace](https://marketplace.visualstudio.com/items?itemName=jkuhnen.RhinoDock). **v0.7.0 is the release candidate** with automatic Rhino 8/9 environment detection and project IntelliSense setup. Breakpoint debugging and `debugpy` integration are not supported.

## Background and motivation

Inspired by [Jingcheng Chen's RhinoPythonForVS](https://github.com/jingcheng-chen/RhinoPythonForVS), Rhino Dock revisits the idea of developing and running Rhino Python scripts from Visual Studio. Rhino 8's CPython 3 support and RhinoCode scripting infrastructure make a new integration possible: an independent implementation for Visual Studio 2026 that uses RhinoCode instead of the legacy IronPython 2.7 and CodeListener workflow.

## What's new in v0.7.0

- **Automatic Rhino 8/9 detection:** Rhino Dock identifies the actual Rhino process version and selects the matching RhinoCode CLI and Python environment (`py39-rh8` or `py313-rh9`).
- **Automatic project IntelliSense:** The Rhino Dock Python Project template and existing loaded Python projects receive the matching project-based search paths without external `.pyproj` rewrites.
- **Instance switching:** Multiple Rhino 8 and Rhino 9 instances can be discovered and selected, with the selected environment updated when switching.
- Automatically generates the project-local `scriptcontext.pyi` typing shim. No manual IntelliSense menu action or project reload is needed when Rhino's stubs already exist.
- For existing Python projects, or when Rhino's stubs have not yet been generated, the manual **Tools > Rhino: Configure Project IntelliSense** command remains available.
- Standalone `.py` files can still be executed, but IntelliSense requires a Visual Studio Python project because PTVS search paths are project-based.

## What's new in v0.5.4

- Mirror Python 3 `print()` output to both **Output > Rhino Dock** in Visual Studio and Rhino's command history.
- Add a **Rhino Dock Python Project** template to **File > New > Project**. It creates a regular PTVS Python project with a simple `main.py` example. Use **Tools > Rhino: Configure Project IntelliSense** once after creation; the template does not yet automate machine-specific search paths.
- Use Rhino Dock naming for newly created IntelliSense typing files and project backups while preserving old extension identifiers for upgrade compatibility.
- Display the trion circular mark as the installed extension icon in Visual Studio.

**Not yet implemented:** Rhino IntelliSense for standalone `.py` files without a project (tracked separately).

## Main features

- Rhino 8 and Rhino 9 CPython script execution from Visual Studio with **Shift+F2**.
- RhinoCommon, `rhinoscriptsyntax`, and `scriptcontext` IntelliSense through the Microsoft Python development workload.
- Live standard output and error output in the **Rhino Dock** Output pane.
- Cooperative cancellation for running scripts.
- Native Visual Studio Error List entries that open Python files at traceback locations, including files outside the current solution.
- Explicit Rhino-instance selection and conservative recovery when execution state is uncertain.
- No Rhino assemblies loaded into the Visual Studio process.

## Download

For the 0.7.0 release candidate, use the generated `RhinoDock-v0.7.0.vsix` artifact. Stable users can download `RhinoDock-v0.5.5.vsix` from the [latest stable GitHub Release](https://github.com/jkuhnen/RhinoDock/releases/tag/v0.5.5), or install the Marketplace version. The archived [v0.4.0 release](https://github.com/jkuhnen/RhinoDock/releases/tag/v0.4.0) remains available for reference.

The VSIX is currently unsigned, so Visual Studio or Windows may warn about an unknown publisher. Download installers only from the official repository's Releases page.

## Visual Studio menu

Rhino Dock groups its commands under **Extensions > Rhino Dock**. Use **Getting Started...** for a short built-in, offline quick start or **About Rhino Dock...** for project links. The `Shift+F2` shortcut continues to run the active Python script. This menu organization is proposed for the next update (not part of Marketplace v0.7.0).

## Quick Start

No Visual Studio extension-development experience is required.

1. Install **Visual Studio 2026** with the **Python development** workload, and install Rhino 8, Rhino 9, or both.
2. Install from the Visual Studio Marketplace, or download the `RhinoDock-v0.7.0.vsix` release artifact, close Visual Studio, run the VSIX installer, and restart Visual Studio.
3. Start Rhino, open Rhino's **ScriptEditor** once, then run `StartScriptServer` in Rhino's command line. Keep Rhino open.
4. Create a **Rhino Dock Python Project** using **File > New > Project**. IntelliSense paths are selected automatically for Rhino 8 or Rhino 9. Existing Python projects are updated through Visual Studio's project system when the selected Rhino instance changes.
5. Open a `.py` file and press **Shift+F2** to run it in Rhino.

A minimal RhinoCommon example:

```python
import Rhino
import scriptcontext

point = Rhino.Geometry.Point3d(10, 20, 0)
scriptcontext.doc.Objects.AddPoint(point)
scriptcontext.doc.Views.Redraw()
print("Added point:", point)
```

Execution messages and Python output appear under **View > Output**; select **Rhino Dock** in the output-source list. Python runtime failures also appear in **View > Error List**. Double-click a Rhino Dock error to open its file at the reported line. To request cancellation, choose **Tools > Rhino: Cancel Running Script**.

During verified first-run testing, IntelliSense became available after **Rhino: Configure Project IntelliSense** and the first Shift+F2 execution. Running a script is not intended to be a technical prerequisite for IntelliSense; if completions do not appear immediately, follow the troubleshooting steps below.

`CodeListener` is not required. Rhino Dock uses the official RhinoCode command-line interface installed with Rhino 8 or Rhino 9.

## Requirements

- Microsoft Visual Studio 2026 with the **Python development** workload.
- Rhino 8.11 or later, Rhino 9, or both; Rhino 8 and Rhino 9 execution were manually verified with Visual Studio 2026.
- Rhino's ScriptServer running in the Rhino instance that should execute the script.
- A Visual Studio Python project for project-level IntelliSense configuration.

Visual Studio 2022 support is an architectural target but has not been manually verified for the current release.

## Troubleshooting

### Rhino commands do not appear in Visual Studio

Confirm that the VSIX is enabled under **Extensions > Manage Extensions**, then restart Visual Studio. This extension does not install into VS Code.

### Visual Studio cannot connect to Rhino

Start Rhino, open ScriptEditor once, and run `StartScriptServer`. In Visual Studio, choose **Tools > Rhino: Diagnose Connection and Stubs**. If several Rhino instances are open, select the intended instance explicitly.

### Rhino API completions do not appear

Verify that the Visual Studio Python development workload is installed. Run **Tools > Rhino: Configure Project IntelliSense**, accept any project reload prompt, and allow Visual Studio time to index the generated search paths. Reopen the project if necessary.

### Shift+F2 does not run the script

Use **Tools > Rhino: Run Active Python Script** to check whether another extension has claimed the keyboard shortcut. Make sure the active document is a saved `.py` file.

### A previous execution is still blocking new runs

Check the Rhino Dock Output pane. The extension deliberately blocks overlapping executions while Rhino may still be running a script. It releases the slot automatically only after it validates a terminal result for that exact execution and Rhino instance. Restart Rhino and Visual Studio only if the execution cannot be reconciled.

## Known limitations

- Breakpoint debugging, debugger attachment, and `debugpy` integration are not supported.
- Execution is save-and-run; there is no automatic file watching or hot reload.
- Cancellation is cooperative and cannot interrupt code that does not yield control in Rhino.
- A genuinely unresolved Rhino execution remains blocked to prevent accidental overlap.
- The publisher is unsigned, so the installer displays a warning.
- Standalone `.py` execution is supported, but IntelliSense requires a Python project.
- A Rhino 8 ScriptServer startup timeout can occur intermittently after Rhino has been running for a long time. Rhino Dock preserves the uncertain execution state and prevents overlap; restarting Rhino 8 and starting ScriptServer again is the safe recovery when the connection is confirmed stale.

## Documentation

- [Installation and usage guide](docs/installation-v040.md)
- [End-to-end Visual Studio 2026 workflow](docs/end-to-end-workflow-vs2026.md)
- [Execution reliability and recovery](docs/execution-reliability-v032.md)
- [IntelliSense integration](docs/intellisense-vs2026.md)
- [Python error navigation](docs/python-error-navigation-v04.md)
- [Acknowledgements and project lineage](docs/acknowledgements.md)
- [v0.4.0 release notes](docs/releases/v0.4.0.md)
- [Marketplace publishing automation](docs/marketplace-publishing.md)

## Acknowledgements

Rhino Dock was conceptually inspired by [Jingcheng Chen's RhinoPythonForVS](https://github.com/jingcheng-chen/RhinoPythonForVS), the pioneering Visual Studio integration for Rhino Python created at [DesignToProduction](https://www.designtoproduction.com/) and shared as an original open-source project. RhinoPythonForVS demonstrated the value of editing, IntelliSense, and send-to-Rhino execution from Visual Studio.

Rhino Dock is an independent modern implementation for Rhino 8 CPython and Visual Studio 2026. It uses McNeel's RhinoCode CLI rather than CodeListener and does not import the original project's source code or assets. Jingcheng Chen and DesignToProduction have not contributed to, reviewed, or endorsed Rhino Dock.

See [Acknowledgements and project lineage](docs/acknowledgements.md) for the technical relationship and attribution details.

## Branding and compatibility

The [trion-derived logo](docs/branding.md) is provided as one SVG image; the product name is rendered as plain text.

The new public name is **Rhino Dock**. Internal identifiers, command GUIDs and existing VSIX identity remain unchanged so users can upgrade. The historical v0.4.0 release remains available under its original name. The GitHub repository is named `RhinoDock`.

## License

Rhino Dock is open-source software licensed under the [MIT License](LICENSE).

The acknowledgement of RhinoPythonForVS records conceptual inspiration only. No license is inferred for that project, and its source code and assets are not included in Rhino Dock.
