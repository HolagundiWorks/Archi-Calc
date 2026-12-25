# Archi Calc

A small, offline Windows calculator for architects, built with WinUI 3 and the IBM Carbon look.
Type dimensions separated by `x` or `×`, using `'` for feet and `"` for inches. One factor is a length, two an area,
three or more a volume. Every result shows in metres and feet. Enter calculates, Esc clears, clicking a result copies it.

Archi Calc was split out of [ARTO](https://github.com/HolagundiWorks/Esti-Desktop) and follows its design: one light theme and Noto Sans.

## Build

Requires the .NET 10 SDK and Windows 10 (19041) or later.

```powershell
dotnet build src/ArchiCalc/ArchiCalc.csproj -c Debug -p:Platform=x64
dotnet test ArchiCalc.slnx
```

## Installer

Requires PowerShell 7 and [NSIS](https://nsis.sourceforge.io/).

```powershell
./packaging/Build-Installer.ps1 -MakeNsis "C:\Program Files (x86)\NSIS\makensis.exe" -Output ./artifacts/Archi-Calc-Setup-x64.exe
```

The installer is per-user (no administrator rights) and installs to `%LOCALAPPDATA%\Programs\Archi Calc`.

## Layout

- `src/ArchiCalc.Core` — parsing and unit conversion, no UI dependencies.
- `src/ArchiCalc` — WinUI 3 app (light Carbon theme, Noto Sans).
- `tests/ArchiCalc.Core.Tests` — xunit tests.
- `packaging` — NSIS script and build script.

## Licence

Apache-2.0. See `LICENSE` and `NOTICE`.
