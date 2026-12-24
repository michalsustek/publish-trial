namespace TextCase;

internal static class ToolVersion
{
    /// <summary>The version of the tool as major.minor.build, read from the assembly version the build stamped from the project file.</summary>
    internal static string Number { get; } =
        typeof(ToolVersion).Assembly.GetName().Version?.ToString(3)
        ?? throw new InvalidOperationException("The assembly has no version.");
}
