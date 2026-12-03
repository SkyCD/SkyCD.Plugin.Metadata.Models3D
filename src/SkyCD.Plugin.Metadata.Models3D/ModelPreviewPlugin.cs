using SkyCD.Plugin.Metadata.Models3D.Export;
using SkyCD.Plugin.Metadata.Models3D.Models;
using SkyCD.Plugin.Metadata.Models3D.Parsing;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Capabilities.Logging;

namespace SkyCD.Plugin.Metadata.Models3D;

public sealed class ModelPreviewPlugin : IMediaPreviewCapability, IPluginLoggerConsumer
{
    private IPluginLogger? logger;

    public void InitializeLogger(IPluginLogger logger) => this.logger = logger;

    public MediaDescriptor Descriptor => ModelSchema.Preview;

    public async Task<MediaPreviewResult> GeneratePreviewAsync(MediaItem item, IMediaSource source,
        IProgress<MediaProgress>? progress, CancellationToken cancellationToken)
    {
        var result = await ModelReader.ReadAsync(item, source, cancellationToken).ConfigureAwait(false);
        var artifact = ModelThumbnail.Render(result.Triangles, cancellationToken, logger);
        progress?.Report(new MediaProgress(1));
        return new(artifact is null ? [] : [artifact]);
    }
}
