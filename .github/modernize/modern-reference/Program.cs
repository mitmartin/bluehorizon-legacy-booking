using BlueHorizon.LegacyBooking.Data;

// MODERNIZED: minimal hosting replaces Global.asax (WebApiApplication / Application_Start)
// and App_Start/WebApiConfig.cs. DI, JSON options, and routing are configured here.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IBookingRepository, LegacyBookingRepository>();
builder.Services.AddEndpointsApiExplorer();

// System.Text.Json (camelCase, UTC) replaces Newtonsoft.Json +
// CamelCasePropertyNamesContractResolver that used to live in WebApiConfig.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "bluehorizon-booking" }));
app.MapControllers();

app.Run();
