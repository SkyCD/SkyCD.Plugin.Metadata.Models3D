[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.Models3D?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.Models3D?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Models3D/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.Models3D/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Models3D/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.Models3D/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Models3D/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# 3D Model Metadata and Preview

A 3D model file stores the shape of an object: a printed part, a game character, a scanned item. This plugin reads the facts those files already carry and keeps them in your catalog: the format, the number of vertices, faces and triangles, the size of the object, and the tool that wrote the file. It also draws a small shaded preview of the shape, so you can recognize each model in your catalog without opening any 3D software. The plugin only reads these files; it never edits, converts or re-saves them.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "3D Model Metadata and Preview" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.Models3D.<version>.nupkg` from the [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Models3D/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the contents of its `lib/` folder into a new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The package carries the plugin together with the geometry and drawing libraries it needs, so no extra files are required.

## Usage

1. Install the plugin as above. It adds no window of its own; it works while SkyCD reads your catalog.
2. Add a folder of model files (**Add To List → From Folder**), or rescan a catalog that already holds them. SkyCD reads every supported file (`.glb`, `.gltf`, `.obj`, `.stl`, `.ply`, `.off`) and records what it finds.
3. Select an entry and press **Alt+Enter** to open **Properties**. The recorded values appear there, for example `Format: GLB`, `VertexCount: 2418`, `TriangleCount: 4800`, `BoundingBoxMax: 1.85 0.42 -0.9`.
4. Switch the browser to a tiles or large-icons view to see the preview picture drawn for each model.

## What this plugin supports

| Format | Extension | Recorded values |
|---|---|---|
| [glTF](https://www.khronos.org/gltf/) | `.gltf` | Version, Generator, ExtensionsUsed, NodeCount, MeshCount, MaterialCount, TextureCount, ImageCount, AnimationCount, SkinCount, PrimitiveCount, HasEmbeddedBuffers, VertexCount, TriangleCount |
| glTF binary (GLB) | `.glb` | Same as glTF |
| [OBJ](https://en.wikipedia.org/wiki/Wavefront_.obj_file) | `.obj` | VertexCount, FaceCount, TriangleCount, ObjectCount, GroupCount, MaterialUseCount, MtlLibraries |
| [STL](https://en.wikipedia.org/wiki/STL_(file_format)) | `.stl` | IsBinary, HeaderText, TriangleCount, VertexCount |
| [PLY](https://paulbourke.net/dataformats/ply/) | `.ply` | Encoding, ElementCount, VertexCount, FaceCount, TriangleCount, Comment |
| [OFF](https://segeval.cs.princeton.edu/public/off_format.html) | `.off` | Encoding, VertexCount, FaceCount, TriangleCount, Comment |

Every entry also carries `Format` (the format name), and `BoundingBoxMin` / `BoundingBoxMax` (three coordinates as `x y z`) once the plugin has read the geometry. `ScanIncomplete` appears when a scan hit one of the limits below. Counts are whole numbers, text values are kept at up to 2000 characters, and list values keep the first 20 entries joined with a semicolon and a space.

The preview plugin renders a shaded picture of the shape, up to 512 by 512 pixels. Models with material colors (glTF and GLB) keep their colors; other formats draw in a default blue-grey.

### Not supported

- Saving, editing or converting model files. This plugin is read-only.
- OBJ material (`.mtl`) files are not opened; only the referenced file names are recorded.
- glTF and GLB files that point to separate buffer (`.bin`) or image files, or that use Draco compression, report their counts only: no bounding box and no preview, because the geometry is not inside the file.
- Point clouds (PLY files without faces) report their vertex count but get no preview.
- Size caps: `.obj`, `.ply` and `.off` files are capped at 8 MB, glTF and GLB at 16 MB; a GLB above 16 MB has its first 4 MB read. A scan stops after 200,000 vertices or 50,000 triangles and sets `ScanIncomplete`.
- A file that cannot be parsed publishes only `Format`, `Valid: false` and a `FailureCode` describing the problem. The entry stays in the catalog.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Models3D/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: install the current .NET SDK (the version this repository pins is in `global.json`). The plugin builds from the published `SkyCD.SDK` package, so no SkyCD checkout is needed. Restore only requires access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test: `dotnet build src/SkyCD.Plugin.Metadata.Models3D/SkyCD.Plugin.Metadata.Models3D.csproj -c Release` and `dotnet test tests/SkyCD.Plugin.Metadata.Models3D.Tests/SkyCD.Plugin.Metadata.Models3D.Tests.csproj -c Release`.
- The tests build their model fixtures in memory (`ModelFixtures.cs`); there are no external sample files to keep in sync.

Licensed under [MIT](LICENSE). Bundled dependencies (SharpGLTF.Core, SkiaSharp) retain their own licenses.