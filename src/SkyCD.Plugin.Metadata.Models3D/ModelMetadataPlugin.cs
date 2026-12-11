using System.Collections.Generic;
using SkyCD.Plugin.Metadata.Models3D.Models;
using SkyCD.Plugin.Metadata.Models3D.Parsing;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Models3D;

public sealed class ModelMetadataPlugin : IMetadataGatherer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "Model Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    public string OutputSchemaId => "skycd.models.metadata";
    public int OutputSchemaVersion => 1;
    public IReadOnlyList<string> OutputPropertyKeys => ModelSchema.MetadataPropertyKeys;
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
        foreach (var (key, value) in result.Values)
            properties[key] = value;

        input.Progress?.Report(new MediaProgress(1));
        return MetadataGatheringResult.Success(SourceId);
    }
}
