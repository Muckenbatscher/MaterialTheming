using MaterialTheming.Tests.TestThemeDiscovery.Json;
using MaterialTheming.Tests.ThemeCreation;
using System.Text.Json;

namespace MaterialTheming.Tests.TestThemeDiscovery;

internal class TestThemeProvider
{
    private const string GeneratedThemesDirectory = "GeneratedTestThemes";

    private readonly IReadOnlyDictionary<string, TestThemeSerialization> _testThemes;

    public TestThemeProvider()
    {
        _testThemes = LoadTestThemes();
    }
    
    public static IEnumerable<string> GetTestThemeNames()
    {
        var themeNames = LoadTestThemes().Keys;
        return themeNames
            .OrderBy(themeName => themeName, StringComparer.Ordinal);
    }

    public TestTheme GetTestTheme(string themeName)
    {
        if (!_testThemes.TryGetValue(themeName, out var testTheme))
            throw new KeyNotFoundException($"No generated test theme named '{themeName}' was found.");

        return CreateThemeColors(testTheme);
    }

    private static Dictionary<string, TestThemeSerialization> LoadTestThemes()
    {
        var generatedThemesPath = Path.Combine(AppContext.BaseDirectory, GeneratedThemesDirectory);
        var testThemesByName = new Dictionary<string, TestThemeSerialization>(StringComparer.Ordinal);
        foreach (var filePath in Directory.EnumerateFiles(generatedThemesPath, "*.json", SearchOption.AllDirectories))
        {
            var jsonContent = File.ReadAllText(filePath);
            var testThemes = JsonSerializer.Deserialize<TestThemeSerialization[]>(jsonContent)
                ?? throw new InvalidDataException($"No test themes were found in '{filePath}'.");

            foreach (var testTheme in testThemes)
                testThemesByName.Add(testTheme.Name, testTheme);
        }

        return testThemesByName;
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
