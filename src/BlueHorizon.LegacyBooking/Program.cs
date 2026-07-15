using BlueHorizon.LegacyBooking.Data;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddScoped<IBookingRepository, LegacyBookingRepository>();

var app = builder.Build();

app.UseRouting();
app.MapControllers();

app.Run();
