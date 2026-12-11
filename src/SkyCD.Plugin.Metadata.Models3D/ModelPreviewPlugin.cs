using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Properties;
using SkyCD.Plugin.Metadata.Models3D.Export;
using SkyCD.Plugin.Metadata.Models3D.Models;
using SkyCD.Plugin.Metadata.Models3D.Parsing;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.SDK.Capabilities.Logging;

namespace SkyCD.Plugin.Metadata.Models3D;

public sealed class ModelPreviewPlugin(ILogger? logger = null) : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Model Preview";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    public string OutputSchemaId => "skycd.models.preview";
    public int OutputSchemaVersion => 2;
    public IReadOnlyList<string> OutputPropertyKeys => ModelSchema.PreviewPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => ModelSchema.Extensions;
    public IReadOnlyList<string> SupportedContentTypes => ModelSchema.ContentTypes;
    public int GatheringPriority => 10;
    public bool IsOptIn => false;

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

        properties[KnownPropertyKeys.Thumbnail] = artifact;
        return MetadataGatheringResult.Success(SourceId);
    }
}
