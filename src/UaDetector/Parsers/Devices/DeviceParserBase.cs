using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using UaDetector.Abstractions.Enums;
using UaDetector.Models;
using UaDetector.Registries;
using UaDetector.Utilities;

namespace UaDetector.Parsers.Devices;

internal abstract class DeviceParserBase
{
    private static string? BuildModel(string model, Match match)
    {
        model = ParserExtensions.FormatWithMatch(model, match).Replace('_', ' ');
        model = Regex.Replace(model, " TD$", string.Empty, RegexOptions.IgnoreCase);

        return model is null or { Length: 0 } or "Build" ? null : model.Trim();
    }

    public abstract bool TryParse(
        string userAgent,
        string restoredUserAgent,
        [NotNullWhen(true)] out DeviceInfoInternal? result
    );

    protected static bool TryParse(
        string userAgent,
        IReadOnlyList<Device> devices,
        RegexChunks chunks,
        [NotNullWhen(true)] out DeviceInfoInternal? result
    )
    {
        if (!chunks.TryMatch(devices, userAgent, out var matchedDevice, out var match))
        {
            result = null;
            return false;
        }

        // Generic rules have no real brand.
        string? brand = BrandRegistry.ContainsName(matchedDevice.Brand)
            ? matchedDevice.Brand
            : null;
        DeviceType? type = matchedDevice.Type;
        string? model = null;

        if (matchedDevice.Model?.Length > 0)
        {
            model = BuildModel(matchedDevice.Model, match);
        }

        if (
            matchedDevice is { ModelVariants: { } modelVariants, ModelChunks: { } modelChunks }
            && modelChunks.TryMatch(
                modelVariants,
                userAgent,
                out var deviceModel,
                out var modelMatch
            )
        )
        {
            if (deviceModel.Name?.Length > 0)
            {
                model = BuildModel(deviceModel.Name, modelMatch);
            }

            if (deviceModel.Brand?.Length > 0 && BrandRegistry.ContainsName(deviceModel.Brand))
            {
                brand = deviceModel.Brand;
            }

            if (deviceModel.Type is not null)
            {
                type = deviceModel.Type;
            }
        }

        result = new DeviceInfoInternal
        {
            Type = type,
            Brand = brand,
            Model = model,
        };
        return true;
    }
}
