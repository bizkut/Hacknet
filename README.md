# Hacknet - Labyrinths 5.069 (15083)

Decompiled and recompiled source code for Hacknet with Labyrinths DLC.

## About

This repository contains the source code for Hacknet, extracted using JetBrains decompiler and fixed to compile successfully with modern .NET tooling.

## Build Requirements

- .NET Framework 4.8
- Visual Studio 2022 (or MSBuild)
- FNA framework (included)

## Building

```powershell
msbuild Hacknet.sln /p:Configuration=Release
```

Output will be in `Source/bin/Release/Hacknet.exe`

## Decompiler Fixes Applied

The decompiled code contained various artifacts that required manual correction:

### Type Cast Issues
- `(string)(object)byte` → `byte.ToString()`
- `(string)(object)char` → `char.ToString()`
- Fixed in: `ThemeManager.cs`, `TextInputHook.cs`, `Utils.cs`, `SQLExploitExe.cs`, `ScreenManager.cs`, `MainMenu.cs`, `FileEntry.cs`, `DisplayModule.cs`, `CrashModule.cs`

### Invalid Syntax Patterns
- `__Null` type references → proper `null` initialization
- `closure_0` variable references → correct outer class instance access
- `.Address()` array method calls → direct `[x, y]` indexer access
- Invalid `this.ret` in lambdas → local `ret` variable access
- `^ref` prefix syntax → removed invalid dereference

### Invalid Attributes
- Removed `[assembly: Extension]` from `AssemblyInfo.cs`

### Variable Scope Issues
- Fixed pattern matching scope in `Programs.cs`, `ExtensionTests.cs`
- Fixed Monitor.Enter/Exit unassigned variable patterns

## Project Configuration Updates

- Target Framework: v4.0 → v4.8
- C# Language Version: 7.3 → latest

## Usage

Copy the compiled `Hacknet.exe` to your Hacknet game installation directory (replace the original).

## Legal

This repository is for educational purposes only. Hacknet is © Matt Trobbiani / Team Fractal Alligator.
