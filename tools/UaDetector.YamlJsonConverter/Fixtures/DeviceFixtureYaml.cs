namespace UaDetector.YamlJsonConverter.Fixtures;

public sealed class DeviceFixtureYaml
{
    public required string UserAgent { get; init; }
    public required DeviceInfoYaml Device { get; init; }
}
