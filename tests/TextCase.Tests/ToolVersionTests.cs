namespace TextCase.Tests;

public class ToolVersionTests
{
    [Fact]
    public void NumberIsTheThreePartVersionOfTheTool()
    {
        Assert.Equal("1.0.0", ToolVersion.Number);
    }
}
