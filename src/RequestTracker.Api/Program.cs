using System.Text.Json.Serialization;
using RequestTracker.Repositories;
using RequestTracker.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5000");

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

var jsonPath = Path.Combine(
    builder.Environment.ContentRootPath, "Data", "requests.json");

builder.Services.AddSingleton<IRequestRepository>(
    _ => new JsonRequestRepository(jsonPath));
builder.Services.AddScoped<IRequestService, RequestService>();

var app = builder.Build();

app.MapControllers();
app.Run();
