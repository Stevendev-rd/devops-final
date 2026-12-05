var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Greeting.GetMessage());

app.Run();

public static class Greeting
{
    public static string GetMessage()
    {
        return "Hola mundo";
    }
}