using System.Collections.Generic;
using SkyCD.Plugin.Metadata.Models3D.Models;
using SkyCD.Plugin.Metadata.Models3D.Parsing;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Models3D;

public sealed class ModelMetadataPlugin : IMetadataGatherer
{
    public string SourceId => Descriptor.Schema.Id;
    public string DisplayName => "Model Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public MediaDescriptor FileDescriptor => Descriptor;

    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input) =>
        input.File is not null && input.FileSource is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, string> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Success(SourceId, null, NoFacts));

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, string> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        var data = await ExtractAsync(input.File!, input.FileSource!, input.Progress, cancellationToken).ConfigureAwait(false);
        return new MetadataGatheringResult(SourceId, null, true, NoFacts, null) { Extraction = data };
    }

    private static readonly IReadOnlyDictionary<string, string> NoFacts = new Dictionary<string, string>();

    public MediaDescriptor Descriptor => ModelSchema.Metadata;

    public async Task<MediaExtractionResult> ExtractAsync(MediaItem item, IMediaSource source,
        IProgress<MediaProgress>? progress, CancellationToken cancellationToken)
    {
        var result = await ModelReader.ReadAsync(item, source, cancellationToken).ConfigureAwait(false);
        progress?.Report(new MediaProgress(1));
        return new(result.Values);
    }
}
