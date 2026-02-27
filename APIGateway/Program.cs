using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Configuration to load Ocelot
builder.Configuration.SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("ocelot.json", 
    optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

// Add ocelot with above configuration
builder.Services.AddOcelot(builder.Configuration);

// Use ocelot middleware
var app = builder.Build();
app.UseOcelot();


app.Run();
