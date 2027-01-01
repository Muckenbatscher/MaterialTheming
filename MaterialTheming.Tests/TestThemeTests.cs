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
    [DynamicData(nameof(GetTestThemeIdentifierParameters))]
    public void ValidateTheme(TestThemeIdentifier identifier)
    {
        var theme = _testThemeProvider.GetTestTheme(identifier.InputKey);
        var result = ThemeValidator.ValidateThemeColors(theme);
        Assert.IsTrue(result.IsValid, result.GetFailedValidationMessage());
    }

    public static IEnumerable<object[]> GetTestThemeIdentifierParameters()
    {
        return TestThemeProvider.GetTestThemeIdentifiers()
            .Select(inputs => new object[] { inputs });
    }
}
