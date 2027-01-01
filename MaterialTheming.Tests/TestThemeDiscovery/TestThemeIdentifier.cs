namespace MaterialTheming.Tests.TestThemeDiscovery;

public sealed record TestThemeIdentifier
{
    public required string Name { get; set; }
    public required TestThemeInputKey InputKey { get; set; }

    public override string ToString() => Name;
}
