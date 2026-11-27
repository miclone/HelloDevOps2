using HelloDevOps2.Api;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from HelloDevOps2!");
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/greet/{name}", (string name) => Greeter.Greet(name));

app.Run();
