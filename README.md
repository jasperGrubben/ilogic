# ilogic

Autodesk Inventor automation: flange (Flenzen) assembly processing and
dimension-based block (Blokje) IPT generation, with Vault checkout for flanges.

Two implementations of the same framework, side by side:

- `rules/V3/` : VB framework, loaded in documents via `AddVbFile` from the
  `L:\CAD_Conf2025\...` rule folder. Flens remains in VB; Blokje is dispatched
  from its `Main.vb` entry to the C# DLL.
- `src/` : C# class library + `shims/` + tests. The C# port, including Blokje.

## Framework shape (both versions)

- Core: dispatch host, input/task models, file helpers, logging.
- Features register a runner per type name; the document rule stays a thin shim.
- Adding a type: one runner file + one registration line.

## Build the C# version

Inventor 2025 hosts .NET 8, so the library targets `net8.0-windows`
(Inventor 2024 and older host .NET Framework 4.8; retarget `net48` there).

1. Install the .NET SDK (8.x) and the C# Dev Kit extension in VS Code.
2. `dotnet build src/MyInventorLogic -c Release`
   - The Inventor API assemblies come from the `Autodesk.Inventor.Sdk` NuGet
     package (Autodesk DLLs, redistributed for development convenience;
     `InventorVersion` picks 2025/2026/2027). No local Inventor needed.
   - On a machine with Inventor: adjust `InventorBin` in the csproj; the DLL
     is copied to `$(InventorBin)\iLogicAdd` automatically.
3. `dotnet test tests/MyInventorLogic.Tests`

CI: `.github/workflows/build.yml` builds and tests every push/PR to main.

## Run it

For the standalone C# path, paste `shims/Main.vb` into the document iLogic rule.
The active V3 rule can also dispatch `Type = "Blokje"` to the C# DLL.

For `Type = "Blokje"`, this C# shim reads `Lengte`, `Breedte`, and `Hoogte`.
The C# feature creates an IPT named `lengthxwidthxheight.ipt` in the `blokje`
output folder, using `blokje.ipt` as its template.

## Conventions

- One public entry per feature, max 2 arguments per function.
- Units: the Inventor API works in internal units (cm, cm^2, radian).
- No `Imports Inventor` in merged rule files; the DLL version references
  `Inventor.*` explicitly. Keep it that way to avoid built-in shadowing.
- Debugging: build to `iLogicAdd`, then attach to `Inventor.exe`. Breakpoints
  just work.
