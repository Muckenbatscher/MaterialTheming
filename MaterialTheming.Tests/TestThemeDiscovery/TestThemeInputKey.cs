using MaterialTheming.Tests.TestThemeDiscovery.Json;

namespace MaterialTheming.Tests.TestThemeDiscovery;

public sealed record TestThemeInputKey(
    string Color,
    string? SecondColor,
    string Variant,
    int SpecVersion,
    string Platform,
    bool IsDark,
    double ContrastLevel)
{
    internal static TestThemeInputKey FromInputs(InputsSerialization inputs)
        => new(
            inputs.Color,
            inputs.SecondColor,
            inputs.Variant,
            inputs.SpecVersion,
            inputs.Platform,
            inputs.IsDark,
            inputs.ContrastLevel);
}
