using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Properties;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Models3D.Models;

internal static class ModelSchema
{
    internal static readonly IReadOnlyList<string> Extensions = [".glb", ".gltf", ".obj", ".stl", ".ply", ".off"];
    internal static readonly IReadOnlyList<string> ContentTypes = ["model/gltf-binary", "model/gltf+json", "model/stl"];

}
