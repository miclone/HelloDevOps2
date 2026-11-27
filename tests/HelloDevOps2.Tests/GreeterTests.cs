using HelloDevOps2.Api;
using Xunit;

namespace HelloDevOps2.Tests;

public class GreeterTests
{
    [Fact]
    public void Greet_WithName_ReturnsGreeting()
    {
        Assert.Equal("Hello, Michael!", Greeter.Greet("Michael"));
    }

    [Fact]
    public void Greet_Empty_ReturnsStranger()
    {
        Assert.Equal("Hello, stranger!", Greeter.Greet(""));
    }
}