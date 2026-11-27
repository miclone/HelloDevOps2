namespace HelloDevOps2.Api;

public static class Greeter
{
    public static string Greet(string name)
    {
        return string.IsNullOrWhiteSpace(name) ? "Hello, stranger!" : $"Hello, {name}!";
    }
}