namespace BlueHorizon.BookingApi.Models;

public sealed class Booking
{
    public required string ConfirmationNumber { get; set; }
    public required string SailingCode { get; set; }
    public required string GuestName { get; set; }
    public int Guests { get; set; }
    public string CabinClass { get; set; } = "Inside";
    public decimal Total { get; set; }
    public string Status { get; set; } = "Confirmed";
    public DateTimeOffset CreatedUtc { get; set; }
}
