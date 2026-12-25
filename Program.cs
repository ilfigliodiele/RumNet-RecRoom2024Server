var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Use(async (ctx, next) =>
{
    await next();
    Console.WriteLine($"{ctx.Response.StatusCode} {ctx.Request.Method} {ctx.Request.Path}{ctx.Request.QueryString}");
});

// Elenco dei servizi (nomi presi da RecRum 2023): tutti puntano a questo server.
string[] services =
{
    "Accounts",
    "AI",
    "API",
    "Auth",
    "BugReporting",
    "Cards",
    "CDN",
    "Chat",
    "Clubs",
    "CMS",
    "Commerce",
    "Data",
    "DataCollection",
    "Discovery",
    "Econ",
    "GameLogs",
    "Geo",
    "Images",
    "Leaderboard",
    "Link",
    "Lists",
    "Matchmaking",
    "Moderation",
    "Notifications",
    "PlatformNotifications",
    "PlayerSettings",
    "RoomComments",
    "RoomieIntegrations",
    "Rooms",
    "Storage",
    "Strings",
    "StringsCDN",
    "Studio",
    "Thorn",
    "Videos",
    "WWW",
};

app.MapGet("/", (HttpRequest req) =>
{
    var url = $"{req.Scheme}://{req.Host}";
    return Results.Json(services.ToDictionary(s => s, _ => url), new System.Text.Json.JsonSerializerOptions());
});
app.MapStubs();

app.Run();
