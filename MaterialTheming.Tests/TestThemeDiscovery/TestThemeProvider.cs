using MaterialTheming.Tests.TestThemeDiscovery.Json;
using MaterialTheming.Tests.ThemeCreation;
using System.Text.Json;

namespace MaterialTheming.Tests.TestThemeDiscovery;

internal class TestThemeProvider
{
    private const string GeneratedThemesDirectory = "GeneratedTestThemes";

    private readonly IReadOnlyDictionary<TestThemeInputKey, TestThemeSerialization> _testThemes;

    public TestThemeProvider()
    {
        _testThemes = LoadTestThemes()
            .ToDictionary(testTheme => TestThemeInputKey.FromInputs(testTheme.Inputs));
    }

    public static IEnumerable<TestThemeIdentifier> GetTestThemeIdentifiers()
    {
        return LoadTestThemes()
            .Select(testTheme =>
            {
                return new TestThemeIdentifier()
                {
                    Name = testTheme.Name,
                    InputKey = TestThemeInputKey.FromInputs(testTheme.Inputs)
                };
            })
            .OrderBy(inputs => inputs.InputKey.Variant, StringComparer.Ordinal)
            .ThenBy(inputs => inputs.InputKey.SpecVersion)
            .ThenBy(inputs => inputs.InputKey.Platform, StringComparer.Ordinal)
            .ThenBy(inputs => inputs.InputKey.IsDark)
            .ThenBy(inputs => inputs.InputKey.ContrastLevel)
            .ThenBy(inputs => inputs.InputKey.Color, StringComparer.Ordinal)
            .ThenBy(inputs => inputs.InputKey.SecondColor, StringComparer.Ordinal);
    }

    public TestTheme GetTestTheme(TestThemeInputKey inputs)
    {
        if (!_testThemes.TryGetValue(inputs, out var testTheme))
            throw new KeyNotFoundException($"No generated test theme matching inputs '{inputs}' was found.");

        return CreateThemeColors(testTheme);
    }

    private static List<TestThemeSerialization> LoadTestThemes()
    {
        var generatedThemesPath = Path.Combine(AppContext.BaseDirectory, GeneratedThemesDirectory);
        var testThemes = new List<TestThemeSerialization>();
        foreach (var filePath in Directory.EnumerateFiles(generatedThemesPath, "*.json", SearchOption.AllDirectories))
        {
            var jsonContent = File.ReadAllText(filePath);
            var fileThemes = JsonSerializer.Deserialize<TestThemeSerialization[]>(jsonContent)
                ?? throw new InvalidDataException($"No test themes were found in '{filePath}'.");

            testThemes.AddRange(fileThemes);
        }

        return testThemes;
    }

    private static TestTheme CreateThemeColors(TestThemeSerialization testTheme)
    {
        var builtFromInputs = testTheme.Inputs.CreateThemeColors();
        var controlOutputs = testTheme.Outputs.CreateThemeColors();
        return new TestTheme(
            Name: testTheme.Name,
            GeneratedThemeColors: builtFromInputs,
            ExpectedThemeColors: controlOutputs);
    }

}
