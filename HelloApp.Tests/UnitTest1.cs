namespace HelloApp.Tests;

public class GreeterTests
{
    private readonly Greeter _greeter = new();

    [Fact]
    public void Greet_WithName_ReturnsPersonalizedMessage()
    {
        var result = _greeter.Greet("Alice");
        Assert.Equal("Hello, Alice!", result);
    }

    [Fact]
    public void Greet_WithEmptyString_ReturnsDefaultMessage()
    {
        var result = _greeter.Greet("");
        Assert.Equal("Hello, World!", result);
    }

    [Fact]
    public void Greet_WithWhitespace_ReturnsDefaultMessage()
    {
        var result = _greeter.Greet("   ");
        Assert.Equal("Hello, World!", result);
    }

    [Theory]
    [InlineData("Bob")]
    [InlineData("GitHub Actions")]
    [InlineData("World")]
    public void Greet_WithVariousNames_ReturnsCorrectFormat(string name)
    {
        var result = _greeter.Greet(name);
        Assert.StartsWith($"Hello, {name}!", result);
    }
}
