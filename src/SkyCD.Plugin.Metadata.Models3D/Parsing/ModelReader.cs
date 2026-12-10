using SkyCD.SDK.Capabilities.Properties;
using System.Text.Json;
using SkyCD.Plugin.Metadata.Models3D.Exceptions;
using SkyCD.Plugin.Metadata.Models3D.Models;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.Models3D.Parsing;

internal static class ModelReader
{
    public static async Task<(IReadOnlyDictionary<string, object> Values, List<ModelTriangle> Triangles)> ReadAsync(
        MetadataGatheringInput input, IDictionary<string, object> properties, CancellationToken cancellation)
    {
        cancellation.ThrowIfCancellationRequested();
        var mimeType = properties.TryGetValue(KnownPropertyKeys.MimeType, out var value) ? value as string : null;
        var format = input.FileExtension switch
        {
            "gltf" => "glTF",
            "glb" => "GLB",
            "obj" => "OBJ",
            "stl" => "STL",
            "ply" => "PLY",
            "off" => "OFF",
            _ => mimeType?.ToLowerInvariant() switch
            {
                "model/gltf+json" => "glTF",
                "model/gltf-binary" => "GLB",
                "model/stl" => "STL",
                _ => ""
            }
        };

        var source = input.Stream;
        long? knownLength = source.CanSeek ? source.Length :
            properties.TryGetValue("Length", out var size) && size is long reportedLength ? reportedLength : null;
        var limit = format switch
        {
            "GLB" when knownLength > 16 * 1024 * 1024 => 4 * 1024 * 1024,
            "GLB" or "glTF" => 16 * 1024 * 1024,
            _ => 8 * 1024 * 1024
        };
        var data = new byte[(int)Math.Clamp(knownLength ?? limit, 0, limit)];
        try
        {
            var offset = 0;
            while (offset < data.Length)
            {
                cancellation.ThrowIfCancellationRequested();
                var count = Math.Min(256 * 1024, data.Length - offset);
                var read = await source.ReadAsync(data.AsMemory(offset, count), cancellation).ConfigureAwait(false);
                if (read == 0)
                {
                    if (knownLength is not null)
                        throw new ModelReadException("Truncated");

                    Array.Resize(ref data, offset);
                    break;
                }

                offset += read;
            }

            var length = knownLength ?? data.Length;
            var scan = new ModelScan(format, knownLength is null ? data.Length == limit : length > data.Length,
                cancellation);
            return Parse(data, length, format, scan);
        }
        catch (ModelReadException error)
        {
            return (Invalid(format, error.Code), []);
        }
    }

    private static (IReadOnlyDictionary<string, object> Values, List<ModelTriangle> Triangles) Parse(
        byte[] data, long length, string format, ModelScan scan)
    {
        try
        {
            switch (format)
            {
                case "GLB": GlbReader.Read(data, length, scan); break;
                case "glTF": GltfReader.Read(data, data, scan); break;
                case "OBJ": ObjReader.Read(CompleteLines(data, scan), scan); break;
                case "STL": StlReader.Read(data, length, scan); break;
                case "PLY": PlyReader.Read(data, scan); break;
                case "OFF": OffReader.Read(CompleteLines(data, scan), scan); break;
                default: throw new ModelReadException("UnsupportedFormat");
            }

            return (scan.Finish(), scan.Triangles);
        }
        catch (ModelReadException error)
        {
            return (Invalid(format, error.Code), []);
        }
        catch (JsonException)
        {
            return scan.Truncated ? (scan.Finish(), scan.Triangles) : (Invalid(format, "InvalidJson"), []);
        }
        catch (SharpGLTF.Validation.DataException)
        {
            return (Invalid(format, "InvalidGeometry"), []);
        }
        catch (Exception error) when (error is InvalidOperationException or ArgumentException or FormatException or OverflowException or IndexOutOfRangeException or EndOfStreamException)
        {
            return (Invalid(format, "InvalidStructure"), []);
        }
    }

    public static byte[] CompleteLines(byte[] data, ModelScan scan) =>
        scan.Truncated ? data[..(Array.LastIndexOf(data, (byte)'\n') + 1)] : data;

    private static Dictionary<string, object> Invalid(string format, string code) => new()
    {
        ["Format"] = format,
        ["Valid"] = false,
        ["FailureCode"] = code
    };
}
