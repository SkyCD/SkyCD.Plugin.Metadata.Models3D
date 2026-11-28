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

        var item = new MediaItem(extension, null, bytes.Length);
        var source = new SequentialSource(bytes);
        var metadata = await new ModelMetadataPlugin().ExtractAsync(item, source, null, default);
        Assert.Equal(3L, metadata.Values.Single(value => value.Key == "VertexCount").Integer);
        Assert.DoesNotContain(metadata.Values, value => value.Key == "Valid");
        Assert.Equal(kind == "oversize", metadata.Values.Any(value => value.Key == "ScanIncomplete"));
        Assert.Equal(kind == "oversize" ? 4 * 1024 * 1024 : bytes.Length, source.BytesRead);
        var preview = await new ModelPreviewPlugin().GeneratePreviewAsync(item, new SequentialSource(bytes), null, default);
        Assert.Empty(preview.Artifacts);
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
        var item = new MediaItem(extension, null, bytes.Length);
        var metadata = await new ModelMetadataPlugin().ExtractAsync(item, new SequentialSource(bytes), null, default);
        Assert.Equal(3, metadata.Values.Count);
        Assert.False(metadata.Values.Single(value => value.Key == "Valid").Boolean);
        Assert.NotEmpty(metadata.Values.Single(value => value.Key == "FailureCode").Text!);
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

    private sealed class SequentialSource(byte[] data) : IMediaSource
    {
        public int BytesRead { get; private set; }
        public long Length => data.Length;

        public ValueTask<ReadOnlyMemory<byte>> ReadAsync(long offset, int count, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Assert.Equal(BytesRead, offset);
            Assert.InRange(count, 1, data.Length - BytesRead);
            BytesRead += count;
            return ValueTask.FromResult<ReadOnlyMemory<byte>>(data.AsMemory((int)offset, count));
        }
    }
}
