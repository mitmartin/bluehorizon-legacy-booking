using BlueHorizon.BookingApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Modernized: ASP.NET Core minimal hosting + built-in DI replaces Global.asax + WebApiConfig.
builder.Services.AddControllers();
builder.Services.AddSingleton<IBookingRepository, BookingRepository>();
builder.Services.AddEndpointsApiExplorer();

// System.Text.Json (camelCase, UTC) replaces Newtonsoft.Json + CamelCasePropertyNamesContractResolver.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "bluehorizon-booking-api" }));
app.MapControllers();

app.Run();

// Exposed for potential integration tests.
public partial class Program { }
