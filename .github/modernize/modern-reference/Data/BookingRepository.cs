using System.Data;
using BlueHorizon.BookingApi.Models;
using Microsoft.Data.SqlClient;

namespace BlueHorizon.BookingApi.Data;

// Modernized from LegacyBookingRepository:
//  - injected IConfiguration replaces static ConfigurationManager.AppSettings / ConnectionStrings
//  - Microsoft.Data.SqlClient + async ADO.NET replaces System.Data.SqlClient (sync)
//  - SemaphoreSlim replaces lock(SyncRoot) so the create path can stay async
public sealed class BookingRepository : IBookingRepository
{
    private readonly IConfiguration _configuration;
    private readonly SemaphoreSlim _gate = new(1, 1);

    private readonly List<Sailing> _sailings =
    [
        new() { Code = "BH-BAH-2026-07", ShipName = "Blue Horizon Voyager", Itinerary = "Bahamas Explorer", DeparturePort = "Miami", DepartureDate = new DateOnly(2026, 7, 18), Nights = 4, StartingPrice = 799m, CabinsAvailable = 42 },
        new() { Code = "BH-CAR-2026-08", ShipName = "Blue Horizon Odyssey", Itinerary = "Eastern Caribbean", DeparturePort = "Port Canaveral", DepartureDate = new DateOnly(2026, 8, 9), Nights = 7, StartingPrice = 1399m, CabinsAvailable = 27 },
        new() { Code = "BH-MED-2026-09", ShipName = "Blue Horizon Meridian", Itinerary = "Western Mediterranean", DeparturePort = "Barcelona", DepartureDate = new DateOnly(2026, 9, 3), Nights = 10, StartingPrice = 2499m, CabinsAvailable = 18 }
    ];

    private readonly List<Booking> _bookings =
    [
        new() { ConfirmationNumber = "BHZ10001", SailingCode = "BH-BAH-2026-07", GuestName = "Avery Stone", Guests = 2, CabinClass = "Balcony", Total = 1898m, Status = "Confirmed", CreatedUtc = DateTimeOffset.UtcNow.AddDays(-12) },
        new() { ConfirmationNumber = "BHZ10002", SailingCode = "BH-CAR-2026-08", GuestName = "Jordan Lee", Guests = 4, CabinClass = "Ocean View", Total = 5596m, Status = "Deposit Due", CreatedUtc = DateTimeOffset.UtcNow.AddDays(-3) }
    ];

    public BookingRepository(IConfiguration configuration) => _configuration = configuration;

    public async Task<IReadOnlyList<Sailing>> GetSailingsAsync(CancellationToken ct = default)
    {
        await TryOpenConfiguredDatabaseAsync(ct);
        return _sailings.OrderBy(s => s.DepartureDate).ToList();
    }

    public async Task<Sailing?> GetSailingAsync(string code, CancellationToken ct = default)
    {
        await TryOpenConfiguredDatabaseAsync(ct);
        return _sailings.FirstOrDefault(s => s.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IReadOnlyList<Booking>> GetBookingsAsync(CancellationToken ct = default)
    {
        await TryOpenConfiguredDatabaseAsync(ct);
        return _bookings.OrderByDescending(b => b.CreatedUtc).ToList();
    }

    public async Task<Booking?> GetBookingAsync(string confirmationNumber, CancellationToken ct = default)
    {
        await TryOpenConfiguredDatabaseAsync(ct);
        return _bookings.FirstOrDefault(b => b.ConfirmationNumber.Equals(confirmationNumber, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<Booking> CreateBookingAsync(BookingRequest request, CancellationToken ct = default)
    {
        await TryOpenConfiguredDatabaseAsync(ct);

        await _gate.WaitAsync(ct);
        try
        {
            var sailing = _sailings.FirstOrDefault(s => s.Code.Equals(request.SailingCode, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException("The requested sailing does not exist.");

            if (request.Guests > sailing.CabinsAvailable)
            {
                throw new InvalidOperationException("Not enough cabins remain for this sailing.");
            }

            sailing.CabinsAvailable -= request.Guests;
            var booking = new Booking
            {
                ConfirmationNumber = "BHZ" + DateTimeOffset.UtcNow.Ticks.ToString()[8..],
                SailingCode = sailing.Code,
                GuestName = request.GuestName,
                Guests = request.Guests,
                CabinClass = string.IsNullOrWhiteSpace(request.CabinClass) ? "Inside" : request.CabinClass!,
                Total = sailing.StartingPrice * request.Guests,
                Status = "Confirmed",
                CreatedUtc = DateTimeOffset.UtcNow
            };

            _bookings.Add(booking);
            return booking;
        }
        finally
        {
            _gate.Release();
        }
    }

    // Modernized: reads DataMode / BookingDatabase from IConfiguration (appsettings.json / env vars),
    // and uses async ADO.NET. Kept as an optional connectivity probe, matching the legacy behavior.
    private async Task TryOpenConfiguredDatabaseAsync(CancellationToken ct)
    {
        var mode = _configuration["DataMode"];
        if (!string.Equals(mode, "SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var connectionString = _configuration.GetConnectionString("BookingDatabase");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        await using var connection = new SqlConnection(connectionString);
        await using var command = new SqlCommand("SELECT 1", connection) { CommandType = CommandType.Text };
        await connection.OpenAsync(ct);
        await command.ExecuteScalarAsync(ct);
    }
}
