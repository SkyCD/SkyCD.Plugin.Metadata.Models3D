using SkyCD.Plugin.Metadata.Models3D.Export;
using SkyCD.Plugin.Metadata.Models3D.Models;
using SkyCD.Plugin.Metadata.Models3D.Parsing;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Capabilities.Logging;

namespace SkyCD.Plugin.Metadata.Models3D;

public sealed class ModelPreviewPlugin : IMetadataGatherer, IPluginLoggerConsumer
{
    public string SourceId => Descriptor.Schema.Id;
    public string DisplayName => "Model Preview";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public MediaDescriptor FileDescriptor => Descriptor;

    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private IPluginLogger? logger;

    public void InitializeLogger(IPluginLogger logger) => this.logger = logger;

    public MediaDescriptor Descriptor => ModelSchema.Preview;

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(target, input, properties))
            return MetadataGatheringResult.Skip(SourceId);

        var result = await ModelReader.ReadAsync(input, properties, cancellationToken).ConfigureAwait(false);
        var artifact = ModelThumbnail.Render(result.Triangles, cancellationToken, logger);
        input.Progress?.Report(new MediaProgress(1));
        if (artifact is null)
            return MetadataGatheringResult.Skip(SourceId);

        properties[MetadataPropertyNames.Preview] = artifact;
        return MetadataGatheringResult.Success(SourceId);
    }
}
