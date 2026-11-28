# 3D Model Metadata and Preview for SkyCD

Read mesh structure and dimensions and create thumbnails for supported geometry.

## Install and use

In SkyCD 3, open **Options → Plugins → Browse**, search for **3D Model Metadata and Preview**, and install it. Restart SkyCD to load the plugin.

## Supported formats

[glTF and GLB](https://www.khronos.org/gltf/), [OBJ](https://en.wikipedia.org/wiki/Wavefront_.obj_file), [OFF](https://segeval.cs.princeton.edu/public/off_format.html), [STL](https://en.wikipedia.org/wiki/STL_(file_format)), and [PLY](https://paulbourke.net/dataformats/ply/).

## Run the tests

Run the test suite with the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source.

    dotnet test tests/SkyCD.Plugin.Metadata.Models3D.Tests/SkyCD.Plugin.Metadata.Models3D.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) accompanies the extracted code.
