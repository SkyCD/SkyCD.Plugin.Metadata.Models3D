using System.Collections.Generic;
using SkyCD.Plugin.Metadata.Models3D.Models;
using SkyCD.Plugin.Metadata.Models3D.Parsing;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Models3D;

public sealed class ModelMetadataPlugin : IMetadataGatherer
{
    public string SourceId => "skycd.models.metadata";
    public string DisplayName => "Model Metadata";
    public bool IsSupported(MetadataGatheringInput input) =>
        input.MatchesFile(Extensions, ContentTypes);

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private static IReadOnlyList<string> Extensions => ModelSchema.Extensions;
    private static IReadOnlyList<string> ContentTypes => ModelSchema.ContentTypes;
    public int GatheringPriority => 10;
    public bool IsOptIn => false;

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(input))
            return MetadataGatheringResult.Skip(SourceId);

        var result = await ModelReader.ReadAsync(input, properties, cancellationToken).ConfigureAwait(false);
        foreach (var (key, value) in result.Values)
            properties[key] = value;

        input.Progress?.Report(new MediaProgress(1));
        return MetadataGatheringResult.Success(SourceId);
    }
}
