using BlueHorizon.LegacyBooking.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BlueHorizon.LegacyBooking.Data
{
    public class LegacyBookingRepository
    {
        private static readonly object SyncRoot = new object();
        private static readonly List<Sailing> Sailings = new List<Sailing>
        {
            new Sailing { Code = "BH-BAH-2026-07", ShipName = "Blue Horizon Voyager", Itinerary = "Bahamas Explorer", DeparturePort = "Miami", DepartureDate = new DateTime(2026, 7, 18), Nights = 4, StartingPrice = 799m, CabinsAvailable = 42 },
            new Sailing { Code = "BH-CAR-2026-08", ShipName = "Blue Horizon Odyssey", Itinerary = "Eastern Caribbean", DeparturePort = "Port Canaveral", DepartureDate = new DateTime(2026, 8, 9), Nights = 7, StartingPrice = 1399m, CabinsAvailable = 27 },
            new Sailing { Code = "BH-MED-2026-09", ShipName = "Blue Horizon Meridian", Itinerary = "Western Mediterranean", DeparturePort = "Barcelona", DepartureDate = new DateTime(2026, 9, 3), Nights = 10, StartingPrice = 2499m, CabinsAvailable = 18 }
        };

        private static readonly List<Booking> Bookings = new List<Booking>
        {
            new Booking { ConfirmationNumber = "BHZ10001", SailingCode = "BH-BAH-2026-07", GuestName = "Avery Stone", Guests = 2, CabinClass = "Balcony", Total = 1898m, Status = "Confirmed", CreatedUtc = DateTime.UtcNow.AddDays(-12) },
            new Booking { ConfirmationNumber = "BHZ10002", SailingCode = "BH-CAR-2026-08", GuestName = "Jordan Lee", Guests = 4, CabinClass = "Ocean View", Total = 5596m, Status = "Deposit Due", CreatedUtc = DateTime.UtcNow.AddDays(-3) }
        };

        public IEnumerable<Sailing> GetSailings()
        {
            TryOpenConfiguredDatabase();
            return Sailings.OrderBy(s => s.DepartureDate).ToList();
        }

        public Sailing GetSailing(string code)
        {
            TryOpenConfiguredDatabase();
            return Sailings.FirstOrDefault(s => s.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Booking> GetBookings()
        {
            TryOpenConfiguredDatabase();
            return Bookings.OrderByDescending(b => b.CreatedUtc).ToList();
        }

        public Booking GetBooking(string confirmationNumber)
        {
            TryOpenConfiguredDatabase();
            return Bookings.FirstOrDefault(b => b.ConfirmationNumber.Equals(confirmationNumber, StringComparison.OrdinalIgnoreCase));
        }

        public Booking CreateBooking(BookingRequest request)
        {
            TryOpenConfiguredDatabase();
            var sailing = GetSailing(request.SailingCode);
            if (sailing == null)
            {
                throw new InvalidOperationException("The requested sailing does not exist.");
            }

            if (request.Guests > sailing.CabinsAvailable)
            {
                throw new InvalidOperationException("Not enough cabins remain for this sailing.");
            }

            lock (SyncRoot)
            {
                sailing.CabinsAvailable -= request.Guests;
                var booking = new Booking
                {
                    ConfirmationNumber = "BHZ" + DateTime.UtcNow.Ticks.ToString().Substring(8),
                    SailingCode = sailing.Code,
                    GuestName = request.GuestName,
                    Guests = request.Guests,
                    CabinClass = string.IsNullOrWhiteSpace(request.CabinClass) ? "Inside" : request.CabinClass,
                    Total = sailing.StartingPrice * request.Guests,
                    Status = "Confirmed",
                    CreatedUtc = DateTime.UtcNow
                };

                Bookings.Add(booking);
                return booking;
            }
        }

        private static void TryOpenConfiguredDatabase()
        {
            var mode = ConfigurationManager.AppSettings["DataMode"];
            if (!string.Equals(mode, "SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var connectionString = ConfigurationManager.ConnectionStrings["BookingDatabase"].ConnectionString;
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT 1", connection))
            {
                command.CommandType = CommandType.Text;
                connection.Open();
                command.ExecuteScalar();
            }
        }
    }
}
