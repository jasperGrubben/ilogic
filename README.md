# MyInventorLogic

C# logic DLL for Autodesk Inventor, called from thin iLogic shims.
All real code lives here (C#, .NET Framework 4.8). The iLogic rules in
documents only parse input and call into this DLL.

## Layout

```
src/MyInventorLogic/   C# class library (RuleRunner entry point)
rules/                 VB shims to paste into iLogic rules
.gitignore             standard Visual Studio ignores
```

## Setup (once)

1. Open `src/MyInventorLogic/MyInventorLogic.csproj`.
2. Set `InventorBin` to your Inventor Bin folder, e.g.
   `C:\Program Files\Autodesk\Inventor 2026\Bin`.
3. Build in Release: `dotnet build -c Release`.
   The build target copies `MyInventorLogic.dll` into `Bin\iLogicAdd\`.
   User DLLs must all live in one folder (that one, or a folder
   registered in iLogic Configuration > DLL list).

## Using a rule

Paste a shim from `rules/` into an iLogic rule:

```vb
AddReference "MyInventorLogic"

Sub Main()
    MyInventorLogic.RuleRunner.Run(ThisDoc.Document)
End Sub
```

## Conventions

- One public static method per rule in `RuleRunner`, max 2 arguments.
- Units: the Inventor API works in internal units (cm, cm^2, radian).
  Convert at the DLL boundary, see `Params.cs`.
- Debugging: build to `iLogicAdd`, then in Visual Studio set
  `Inventor.exe` as Start external program. Breakpoints just work.
