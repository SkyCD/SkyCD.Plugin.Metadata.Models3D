using SkyCD.SDK.Capabilities.Properties;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Models3D.Models;

internal static class ModelSchema
{
    private static readonly string[] Extensions = [".glb", ".gltf", ".obj", ".stl", ".ply", ".off"];
    private static readonly string[] ContentTypes = ["model/gltf-binary", "model/gltf+json", "model/stl"];

    public static MediaDescriptor Metadata { get; } = new MediaDescriptor("skycd.models.metadata", 1,
        [
            "Format", "Version", "Generator", "ExtensionsUsed", "BoundingBoxMin", "BoundingBoxMax", "MtlLibraries", "HeaderText", "Encoding", "Comment", "FailureCode",
            "NodeCount", "MeshCount", "PrimitiveCount", "MaterialCount", "TextureCount", "ImageCount", "AnimationCount", "SkinCount", "VertexCount", "TriangleCount", "ObjectCount", "GroupCount", "FaceCount", "MaterialUseCount", "ElementCount",
            "Valid", "ScanIncomplete", "HasEmbeddedBuffers", "IsBinary"
        ])
    { Extensions = Extensions, ContentTypes = ContentTypes, Priority = 10 };

    public static MediaDescriptor Preview { get; } = new MediaDescriptor("skycd.models.preview", 2, [KnownPropertyKeys.Thumbnail]) { Extensions = Extensions, ContentTypes = ContentTypes, Priority = 10 };
}
