using SkyCD.SDK.Capabilities.Properties;
using System.Text;
using SkyCD.SDK.Capabilities.Media;
using Xunit;

namespace SkyCD.Plugin.Metadata.Models3D.Tests;

public sealed class ModelPluginTests
{
    [Theory]
    [InlineData("external")]
    [InlineData("image")]
    [InlineData("draco")]
    [InlineData("point-cloud")]
    [InlineData("oversize")]
    public async Task MetadataSurvivesWhenPreviewCannotBeProduced(string kind)
    {
        var extension = ".gltf";
        byte[] bytes;
        if (kind == "point-cloud")
        {
            extension = ".ply";
            bytes = ModelFixtures.Ply("ascii", pointCloud: true);
        }
        else if (kind == "oversize")
        {
            extension = ".glb";
            bytes = ModelFixtures.Glb(17 * 1024 * 1024);
        }
        else
        {
            bytes = Encoding.UTF8.GetBytes(ModelFixtures.Gltf(kind == "external" ? "absent.bin" : ModelFixtures.DataUri,
                draco: kind == "draco", externalImage: kind == "image"));
        }

        var source = new SequentialSource(bytes);
        var metadata = await GatherAsync(new ModelMetadataPlugin(), extension, source);
        Assert.Equal(3L, Assert.IsType<long>(metadata["VertexCount"]));
        Assert.DoesNotContain("Valid", metadata.Keys);
        Assert.Equal(kind == "oversize", metadata.ContainsKey("ScanIncomplete"));
        Assert.Equal(kind == "oversize" ? 4 * 1024 * 1024 : bytes.Length, source.BytesRead);
        var preview = await GatherAsync(new ModelPreviewPlugin(), extension, new SequentialSource(bytes));
        Assert.Empty(preview);
    }

    [Theory]
    [InlineData(".obj", "v 0 1 0\nf 1 1 2")]
    [InlineData(".off", "OFF\n3 1 0\n")]
    [InlineData(".ply", "ply\nformat ascii 1.0\n")]
    [InlineData(".stl", "solid unfinished")]
    [InlineData(".gltf", "{")]
    [InlineData(".glb", "glTF")]
    public async Task InvalidSourcesPublishOnlyFailureFields(string extension, string content)
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        var metadata = await GatherAsync(new ModelMetadataPlugin(), extension, new SequentialSource(bytes));
        Assert.Equal(3, metadata.Count);
        Assert.False(Assert.IsType<bool>(metadata["Valid"]));
        Assert.NotEmpty(Assert.IsType<string>(metadata["FailureCode"]));
    }

    [Fact]
    public async Task GatherPublishesAPngPreviewForATriangle()
    {
        var source = new SequentialSource("v 0 0 0\nv 1 0 0\nv 0 1 0\nf 1 2 3\n"u8.ToArray());

        var properties = await GatherAsync(new ModelPreviewPlugin(), ".obj", source);

        var preview = Assert.IsType<MediaPreviewArtifact>(properties[KnownPropertyKeys.Thumbnail]);
        Assert.Equal("image/png", preview.ContentType);
        Assert.True(preview.Data.Span.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }));
    }

    [Fact]
    public void PluginProjectContainsNoDiscoveryManifest()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Directory.Build.props")))
            directory = directory.Parent;
        Assert.NotNull(directory);
        var plugin = Path.Combine(directory.FullName, "src", "SkyCD.Plugin.Metadata.Models3D");
        Assert.Empty(Directory.EnumerateFiles(plugin, "plugin.json", SearchOption.AllDirectories));
    }

    private static async Task<Dictionary<string, object>> GatherAsync(IMetadataGatherer gatherer, string extension,
        SequentialSource source)
    {
        using (source)
        using (var input = new MetadataGatheringInput("fixture" + extension, source))
        {
            var properties = new Dictionary<string, object> { ["Length"] = source.ReportedLength };
            await gatherer.GatherAsync(MetadataTarget.FilePath("fixture" + extension), properties, input, default);
            properties.Remove("Length");
            return properties;
        }
    }

    private sealed class SequentialSource(byte[] data) : MemoryStream(data, writable: false)
    {
        public int BytesRead { get; private set; }
        public long ReportedLength => Length;
        public override bool CanSeek => false;

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Assert.Equal(BytesRead, Position);
            Assert.InRange(buffer.Length, 1, Length - BytesRead);
            var count = Read(buffer.Span);
            BytesRead += count;
            return ValueTask.FromResult(count);
        }
    }
}
