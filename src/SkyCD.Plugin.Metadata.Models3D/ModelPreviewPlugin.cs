using System.Collections.Generic;
using SkyCD.SDK.Database.Catalog.Properties;
using SkyCD.Plugin.Metadata.Models3D.Export;
using SkyCD.Plugin.Metadata.Models3D.Models;
using SkyCD.Plugin.Metadata.Models3D.Parsing;
using SkyCD.SDK.Scanning.Metadata.Gathering;
using Microsoft.Extensions.Logging;

namespace SkyCD.Plugin.Metadata.Models3D;

public sealed class ModelPreviewPlugin(ILogger? logger = null) : IMetadataGathererCapability
{
    public string SourceId => "skycd.models.preview";
    public string DisplayName => "Model Preview";
    public bool IsSupported(MetadataGatheringInput input) =>
        input.MatchesFile(Extensions, ContentTypes);

    private static IReadOnlyList<string> Extensions => ModelSchema.Extensions;
    private static IReadOnlyList<string> ContentTypes => ModelSchema.ContentTypes;
    public int GatheringPriority => 10;
    public bool IsOptIn => false;

    public async Task<MetadataGatheringResult> GatherAsync(MetadataGatheringInput input, IDictionary<string, object> properties,
        CancellationToken cancellationToken)
    {
        if (!IsSupported(input))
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
