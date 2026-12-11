using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Properties;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Models3D.Models;

internal static class ModelSchema
{
    internal static readonly IReadOnlyList<string> Extensions = [".glb", ".gltf", ".obj", ".stl", ".ply", ".off"];
    internal static readonly IReadOnlyList<string> ContentTypes = ["model/gltf-binary", "model/gltf+json", "model/stl"];

    public static readonly IReadOnlyList<string> MetadataPropertyKeys = [
        "Format", "Version", "Generator", "ExtensionsUsed", "BoundingBoxMin", "BoundingBoxMax", "MtlLibraries", "HeaderText", "Encoding", "Comment", "FailureCode",
        "NodeCount", "MeshCount", "PrimitiveCount", "MaterialCount", "TextureCount", "ImageCount", "AnimationCount", "SkinCount", "VertexCount", "TriangleCount", "ObjectCount", "GroupCount", "FaceCount", "MaterialUseCount", "ElementCount",
        "Valid", "ScanIncomplete", "HasEmbeddedBuffers", "IsBinary"
    ];

    public static readonly IReadOnlyList<string> PreviewPropertyKeys = [KnownPropertyKeys.Thumbnail];
}
