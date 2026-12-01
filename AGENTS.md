# BasAutomation: guide for AI coding agents

C# libraries for Autodesk Inventor add-ins (2024-2027). Coding agents read this file
(Claude Code through `CLAUDE.md`). Humans: see `README.md`.

**Building an add-in?** Start from the
[Inventor add-in template](https://github.com/Bas-Automation-Services/InventorAddinTemplate)
instead of this repo. Every add-in made from it has its own `AGENTS.md` and skills (add a
command, add a page, try code in Inventor) that use these libraries the intended way.

## What's where

| Path | Package | Inventor |
|---|---|---|
| `Core/src/BasAutomation.Logging` | Serilog setup: `LoggingHelpers`, `LoggableBase` (a `logger` for classes outside DI) | No |
| `Core/src/BasAutomation.Core` | The contracts and helpers the base classes need | No |
| `Core/src/BasAutomation.UI` | WPF shell window, navigation (`INavigationService`, `IPageService`), `IWindowService`, `IDialogService`, `ViewModelBase`, converters, styles | No |
| `src/BasAutomation.Inventor.Core` | `RibbonPluginBase`, `CommandDefinition`, `ServiceAwareButtonCommandBase`, `InventorClient`, `InventorTransaction`, `SilentOperation`, progress bars, typed iProperty names | Yes |
| `src/BasAutomation.Inventor.Loader` | The COM shim base (`RibbonPluginShim`) that loads an add-in in its own `AssemblyLoadContext`; `.targets` for the shim/implementation split and dev deploy | Yes |

## Build

Needs Inventor installed (the interop comes from
`C:\Program Files\Autodesk\Inventor <version>\Bin\Public Assemblies`) and the .NET 8 SDK
(.NET 10 for 2027).

```
dotnet build BasAutomation.sln -c Release
```

Builds against Inventor 2024 by default, which is what the packages target; they work in
2024-2027. `-p:InventorVersion=2026` builds against another version.

## Rules

- `Logging`, `Core` and `UI` never reference Inventor.
- Public API changes break every add-in built on these packages. Prefer adding over changing;
  keep existing members working.
- Never add Autodesk's interop DLLs to the repo or a package: they are not redistributable.
- Inventor API code follows the same rules as in the template's `AGENTS.md`: database units
  (cm, kg, radians), 1-based collections, the edit document over the active document,
  `InventorTransaction` for undo, Inventor's thread only, no guessed API members.

## Contributing

This repo is a mirror: each release is one commit. Issues are welcome. Pull requests are
applied by hand in the source repo and come back with the next release, so keep them small
and focused.
