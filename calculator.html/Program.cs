var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    var html = File.ReadAllText("htmlpage.html");
    return Results.Content(html, "text/html");
});

app.Run();