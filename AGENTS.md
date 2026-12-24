# AGENTS.md

Notes for anyone, human or AI agent, changing this code. `README.md` covers the features, file formats, project
layout and implementation notes in depth; this file is the short version of how to build, test and change it safely.

## What this is

A Visio-style diagram editor in C# on .NET 10 and Avalonia 11.2, with no MVVM framework: custom `Control`
subclasses draw themselves. It saves its own `.avadiag` format, exports SVG, PDF, PNG/JPEG/WebP/BMP, Mermaid and
`.vsdx`, and imports SVG, Visio drawings and Mermaid flowcharts. One self-contained executable per platform.

## Commands

```bash
dotnet build AVASvgMaker.sln                      # needs the .NET 10 SDK (no global.json)
dotnet test AVASvgMaker.Tests                     # headless (Avalonia.Headless): no window opens
dotnet run --project AVASvgMaker/AVASvgMaker.csproj
dotnet run --project AVASvgMaker/AVASvgMaker.csproj -- --mcp   # the MCP server on stdio, no window (--attach: the open window;
                                                               # --http [ADDRESS:]PORT: over the network, with a token)
AVASVG_SHOOT=1 dotnet test AVASvgMaker.Tests --filter FullyQualifiedName~Screenshots   # refresh Images/ window shots
./build.sh [--version 1.2.0] [--targets "win-x64 osx-arm64"] [--mode aot]               # publish into dist/
./make-guide.sh                                   # rebuild USERGUIDE.pdf from USERGUIDE.md (Tools/GuideBuilder)
```

`nuget.config` adds `packages/` as a package source: it holds `SyntaxColorizer` 1.1.0 (the Mermaid dialog's
highlighter), which is not on nuget.org yet. Keep it until it is.

## Layout

- `AVASvgMaker/Models/`: the shape classes. Each knows its geometry, hit testing and its SVG element.
  - `DiagramShape.cs` is the base; `ConnectorShape.cs` handles glue, ports and end caps.
  - `StencilCatalogue.cs` lists the stencils; `StencilPath.cs` is the unit-square path language.
  - `Chip.cs`/`ChipShape.cs` and `Gate.cs`/`GateShape.cs` are the electronics stencils.
- `AVASvgMaker/Engine/`: document state, files and exporters, with no UI.
  - `DiagramDocument.cs` and `DiagramPage.cs` hold pages and shapes; `UndoStack.cs` keeps snapshots.
  - `DiagramFile.cs` reads and writes `.avadiag` (`CurrentVersion`).
  - `ConnectorRouter.cs` routes connectors around obstacles.
  - `Svg*`, `Pdf*`, `Raster*`, `Mermaid*` and `Visio*` files do import and export.
  - `Preferences.cs` and `StencilLibrary.cs` keep settings and saved shapes.
- `AVASvgMaker/Views/`: self-drawing controls and dialogs. `DrawingCanvas.cs` is the page and its tools.
- `AVASvgMaker/Agents/`: AI agents and the AI Chat. Nothing below `Mcp/` and `Chat/` touches a window.
  - `Mcp/`: the MCP server (ModelContextProtocol.Core, and .AspNetCore for the network door). `DiagramTools*.cs` are
    the tools as `[McpServerTool]` methods; `DiagramServer.cs` the instructions every agent is told, the argument
    checks and the recording of each session's changes; `Recipes.cs` the saved recipes. `Hosting.cs`: handlers touch
    the drawing only through `IDiagramHost.RunAsync` and an `IDiagramSession` (the document, its `UndoStack`, its
    file); `DiagramHost` runs each call on the UI thread, waiting while a dialog is open; `ShapeIds` hands out the
    lasting ids agents use. `LiveListener`/`LiveBridge` (`--mcp --attach`), `NetworkListener` and `McpCommandLine` are
    the same files as AVAPageStream's, CirqAvalonia's and AVA Modeler's, the names apart: fix them together.
  - `Chat/`: the AI Chat's conversation and clients (Claude through the Anthropic SDK, or any OpenAI-compatible
    server), keys, usage, saved chats and the in-process bridge to the server: a copy of AVA Modeler's
    `AVAModeler.Chat` (by way of AVAPageStream), so a fix there may be wanted here.
  - `ChatPanel.cs` (the panel, in `AppTheme`'s colours), `LiveAgents.cs` (the doors and hosts on the window),
    `AgentMain.cs` (`--mcp`: Avalonia headless with Skia), `AgentSettings.cs` (`agents.json` beside `settings.json`).
    `MainWindow.Agents.cs` is the AI menu, the chat's place on the right and Connect an Agent.
- `AVASvgMaker.Tests/`: xUnit 2 tests driving the real window headlessly; `Harness.cs` has the helpers.
- `Tools/GuideBuilder/`: turns `USERGUIDE.md` into `USERGUIDE.pdf` with Skia.
- `manifests/`: the winget manifest submitted for each version (the package itself lives in microsoft/winget-pkgs).

## Rules that keep it working

- **Old files must keep opening.** Every change to `.avadiag` bumps `DiagramFile.CurrentVersion`, adds fields as
  optional, and keeps `FileFormatTests.EveryOlderVersionStillOpens` passing for every version.
- **Screen and export agree.** Text wrapping is done in `DiagramShape.WrapText`, so the line breaks drawn on screen
  are the ones written to SVG. Keep new drawing code and its exporters in step.
- **Tests never touch the user's files.** Settings and saved stencils live in `ApplicationData/AVASvgMaker`
  (`settings.json`, `stencils.json`). Tests point `StencilLibrary.Path` and `Preferences.Path` at a temporary folder
  and put them back afterwards.
- **Tests drive real input.** Drag tests press, move and release through the headless platform rather than
  calling the method a drag would call. Keep new interaction tests that way.
- **The test project is never published.** `build.sh` and the workflow publish `AVASvgMaker/AVASvgMaker.csproj`
  by name. AOT builds (`--mode aot`) are not single files and cannot cross operating systems. The MCP server and
  the AI Chat bind their tools by reflection (the MCP SDK's attribute model), so they aren't expected to work in an
  AOT build, which is never released; the released single-file builds are not trimmed.

- **Agent tools.** Every change an agent makes goes through `DiagramTools.Edit`: one `BeginBatch`, so one undo step,
  and the drawing put back whole if it throws. A batch is several calls squashed into one step afterwards
  (`UndoStack.Squash`). Agents name shapes by `DiagramShape.Uid`, saved in the file; `ShapeIds.Ensure` gives every
  shape one and keeps them unique (a paste brings a copy's). A new tool needs a `[Description]` on it and every
  parameter (snake_case names) and a place in `AgentTests.ToolNames`; every recipe is run call by call by
  `AgentTests`. `read_file` and every other path stay inside the working folder (`Workspace`).
- **No real model, keys or pipe in tests.** `SettingsIsolation` moves `Preferences.Path` (and so `agents.json`, keys,
  token and chats) to a temporary folder before any test; chat tests answer from `FakeModelServer`; test windows get
  key stores of their own (`MainWindow.ChatKeys`) and pipes of their own (`AgentPipe`).

- **The icon** is drawn in `AVASvgMaker/Assets/Icon/AppIcon.svg` (and `AppIcon-small.svg` for 16 to 24 px); run
  `Assets/Icon/make-icons.sh` after changing either and commit the `.ico`, `.png` and `.icns` it writes. Every
  window gets the icon from a style in `App.axaml`, so new windows need nothing. `build.sh` puts the macOS targets
  in `AVASvgMaker.app` (everything published in `Contents/MacOS`, `packaging/macos/Info.plist`, the `.icns`), and
  on a Mac seals it with an ad hoc `codesign` (released macOS builds are made on the workflow's `macos-15` job). CI
  checks every Windows `.exe` embeds the icon (`tools/check_exe_icon.py`) and every program is one self-extracting
  file (`tools/check_single_file.py`); keep both. `--version`/`-v` prints `AVASvgMaker <version>` with no window
  (the version is the csproj's `<Version>`, or the tag's in a release). On Linux, `AVASvgMaker install-desktop` (`DesktopEntry.cs`,
  run by `Program` before any window) writes a desktop entry whose `StartupWMClass` is the window's X11 class,
  `AVASvgMaker`.

## Making a change

- Add or update tests with each change. `dotnet test AVASvgMaker.Tests` must pass.
- Update `README.md` and `USERGUIDE.md` to match; regenerate `USERGUIDE.pdf` with `./make-guide.sh`.
- If the window changes, refresh the screenshots with the command above. The close-ups in `Images/` are taken by
  hand.

## CI and releases

`.github/workflows/release.yml` runs only on a `v*` tag or a manual run, not on every push.

- It runs the tests, then `./build.sh` publishes win-x64/arm64 and linux-x64/arm64 on Linux, and osx-x64/arm64 (as a
  sealed `AVASvgMaker.app`) on `macos-15`, where the arm64 build must start and print its version.
- It also builds the user guide PDF for that version.
- On a tag it makes a draft release (notes: `packaging/release-install.md`, then the changelog), each build job
  uploads its own files to it (no Actions artifacts: the account's artifact storage is full), and the last job
  publishes it only once all seven files are attached.
- A manual run can also build ahead-of-time native binaries for Windows and Linux on a runner of each; these are
  not released.
