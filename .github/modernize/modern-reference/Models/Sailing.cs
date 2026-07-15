namespace BlueHorizon.BookingApi.Models;

// Modernized: mutable class kept because cabin availability is decremented on booking.
public sealed class Sailing
{
    public required string Code { get; set; }
    public required string ShipName { get; set; }
    public required string Itinerary { get; set; }
    public required string DeparturePort { get; set; }
    public DateOnly DepartureDate { get; set; }
    public int Nights { get; set; }
    public decimal StartingPrice { get; set; }
    public int CabinsAvailable { get; set; }
}
