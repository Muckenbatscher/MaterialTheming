using MaterialTheming.Tests.ColorValidation;
using MaterialTheming.Tests.TestThemeDiscovery;

namespace MaterialTheming.Tests;

[TestClass]
public class TestThemeTests
{
    private static TestThemeProvider _testThemeProvider = null!;

    [ClassInitialize]
    public static void Initialize(TestContext _)
        => _testThemeProvider = new TestThemeProvider();

    [TestMethod]
    [DynamicData(nameof(GetTestThemes))]
    public void ValidateTheme(string themeName)
    {
        var theme = _testThemeProvider.GetTestTheme(themeName);
        var result = ThemeValidator.ValidateThemeColors(theme);
        Assert.IsTrue(result.IsValid, result.GetFailedValidationMessage());
    }

    public static IEnumerable<object[]> GetTestThemes()
    {
        return TestThemeProvider.GetTestThemeNames()
            .Select(themeName => new object[] { themeName });
    }
}
