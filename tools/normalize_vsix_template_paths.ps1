param(
    [Parameter(Mandatory = $true)]
    [string] $VsixPath
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem

$resolvedPath = (Resolve-Path -LiteralPath $VsixPath).Path
$temporaryPath = Join-Path (Split-Path -Parent $resolvedPath) (([IO.Path]::GetFileNameWithoutExtension($resolvedPath)) + '.normalized.vsix')
$changed = $false

$inputArchive = [IO.Compression.ZipFile]::OpenRead($resolvedPath)
try {
    $manifestEntry = $inputArchive.GetEntry('extension.vsixmanifest')
    if ($null -eq $manifestEntry) { throw 'VSIX is missing extension.vsixmanifest.' }
    $manifestReader = [IO.StreamReader]::new($manifestEntry.Open())
    try { [xml] $manifest = $manifestReader.ReadToEnd() } finally { $manifestReader.Dispose() }

    $asset = $manifest.SelectSingleNode('//*[local-name()="Asset" and @Type="Microsoft.VisualStudio.ProjectTemplate"]')
    if ($null -eq $asset) { throw 'VSIX has no project-template asset.' }
    $assetRoot = $asset.Path.Trim('/').Replace('\', '/')
    $indexName = $assetRoot + '/templateManifest0.noloc.vstman'
    $indexEntry = $inputArchive.GetEntry($indexName)
    if ($null -eq $indexEntry) { throw "VSIX is missing $indexName." }

    $indexReader = [IO.StreamReader]::new($indexEntry.Open())
    try { [xml] $index = $indexReader.ReadToEnd() } finally { $indexReader.Dispose() }
    foreach ($container in $index.SelectNodes('//*[local-name()="VSTemplateContainer"]')) {
        $relativeNode = $container.SelectSingleNode('*[local-name()="RelativePathOnDisk"]')
        $fileNode = $container.SelectSingleNode('*[local-name()="TemplateFileName"]')
        if ($null -eq $relativeNode -or $null -eq $fileNode) { throw 'Incomplete template manifest entry.' }

        $relative = $relativeNode.InnerText.Trim('/').Replace('\', '/')
        $declared = $assetRoot + '/' + $relative + '/' + $fileNode.InnerText
        if ($null -ne $inputArchive.GetEntry($declared)) { continue }
        if (-not $relative.StartsWith($assetRoot + '/', [StringComparison]::OrdinalIgnoreCase)) {
            throw "Template entry is missing: $declared"
        }

        $corrected = $relative.Substring($assetRoot.Length + 1)
        $correctedEntry = $assetRoot + '/' + $corrected + '/' + $fileNode.InnerText
        if ($null -eq $inputArchive.GetEntry($correctedEntry)) {
            throw "Corrected template entry is missing: $correctedEntry"
        }
        $relativeNode.InnerText = $corrected.Replace('/', '\')
        $changed = $true
    }

    if (-not $changed) {
        Write-Host 'VSIX template paths are already normalized.'
        return
    }

    $outputArchive = [IO.Compression.ZipFile]::Open($temporaryPath, [IO.FileMode]::Create)
    try {
        foreach ($entry in $inputArchive.Entries) {
            $newEntry = $outputArchive.CreateEntry($entry.FullName)
            $source = $entry.Open()
            $destination = $newEntry.Open()
            try {
                if ($entry.FullName -eq $indexName) {
                    $writer = [IO.StreamWriter]::new($destination)
                    try { $writer.Write($index.OuterXml) } finally { $writer.Dispose() }
                } else {
                    $source.CopyTo($destination)
                }
            } finally {
                $source.Dispose()
                $destination.Dispose()
            }
        }
    } finally {
        $outputArchive.Dispose()
    }
} finally {
    $inputArchive.Dispose()
}

Move-Item -LiteralPath $temporaryPath -Destination $resolvedPath -Force
Write-Host 'Normalized VSIX template paths.'
