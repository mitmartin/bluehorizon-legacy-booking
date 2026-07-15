namespace BlueHorizon.LegacyBooking.Models
{
    // MODERNIZED: the mutable DTO becomes an immutable positional record.
    public sealed record BookingRequest(
        string SailingCode,
        string GuestName,
        int Guests,
        string? CabinClass);
}
