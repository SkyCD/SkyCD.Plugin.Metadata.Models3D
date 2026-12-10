using SkyCD.SDK.Capabilities.Properties;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Models3D.Models;

internal static class ModelSchema
{
    private static readonly string[] Extensions = [".glb", ".gltf", ".obj", ".stl", ".ply", ".off"];
    private static readonly string[] ContentTypes = ["model/gltf-binary", "model/gltf+json", "model/stl"];

    public static MediaDescriptor Metadata { get; } = new(Extensions, ContentTypes,
        new("skycd.models.metadata", 1,
        [
            .. Fields("Format Version Generator ExtensionsUsed BoundingBoxMin BoundingBoxMax MtlLibraries HeaderText Encoding Comment FailureCode"),
            .. Fields("NodeCount MeshCount PrimitiveCount MaterialCount TextureCount ImageCount AnimationCount SkinCount VertexCount TriangleCount ObjectCount GroupCount FaceCount MaterialUseCount ElementCount"),
            .. Fields("Valid ScanIncomplete HasEmbeddedBuffers IsBinary")
        ]), 10);

    public static MediaDescriptor Preview { get; } = new(Extensions, ContentTypes,
        new("skycd.models.preview", 2, [new MediaMetadataField(KnownPropertyKeys.Thumbnail)]), 10);

    private static IEnumerable<MediaMetadataField> Fields(string names) =>
        names.Split(' ').Select(name => new MediaMetadataField(name));
}
