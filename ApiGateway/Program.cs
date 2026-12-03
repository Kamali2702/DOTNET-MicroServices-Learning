
var builder = WebApplication.CreateBuilder(args);

// Register YARP and load routing configuration
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// Enable reverse proxy routing
app.MapReverseProxy();

app.Run();

