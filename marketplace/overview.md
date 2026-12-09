# Rhino Dock

**Python development for Rhino 8 and Rhino 9 in Microsoft Visual Studio 2026.**

Rhino Dock detects running Rhino 8 and Rhino 9 instances, selects the matching RhinoCode CLI and Python 3.9/3.13 environment, configures project-based IntelliSense, and executes Python scripts directly in Rhino.

## Features

- Run the active Python script in Rhino with **Shift+F2**.
- RhinoCommon, rhinoscriptsyntax and scriptcontext IntelliSense, **automatically configured for new Rhino Dock Python Projects**.
- Dedicated **Rhino Dock Python Project** template.
- Python print output in both Visual Studio and Rhino.
- Python traceback navigation to the source file and line.
- Select the target Rhino instance and cancel running scripts.

## Getting started

1. Install Visual Studio 2026 with the Python development workload and Rhino 8, Rhino 9, or both.
2. Install Rhino Dock.
3. In Rhino, open ScriptEditor once and run `StartScriptServer`.
4. Create a Rhino Dock Python Project; Rhino 8/9 IntelliSense is configured automatically if ScriptEditor has generated the local stubs.
5. For existing Python projects, use **Tools > Rhino: Configure Project IntelliSense**.
6. Press **Shift+F2** in a saved Python script.

## Notes

Rhino 8.11 or later or Rhino 9 is required. Rhino 8 and Rhino 9 execution have been manually tested with Visual Studio 2026. Support for Visual Studio 2022 has not been manually verified. Standalone Python files can be executed, but IntelliSense requires a Python project. Breakpoint debugging is not supported.

Rhino Dock was inspired by the older IronPython-based RhinoPythonForVS. It is an independent implementation using RhinoCode and does not reuse source code from that project.

Rhino Dock is open source under the MIT License, developed by Johannes Kuhnen.

[GitHub repository](https://github.com/jkuhnen/RhinoDock) | [Issues and support](https://github.com/jkuhnen/RhinoDock/issues) | [Releases](https://github.com/jkuhnen/RhinoDock/releases)
