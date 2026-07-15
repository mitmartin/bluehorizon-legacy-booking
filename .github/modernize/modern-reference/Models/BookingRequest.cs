namespace BlueHorizon.BookingApi.Models;

// Modernized: immutable record + data annotations replace the plain DTO + manual null checks.
public sealed record BookingRequest(
    string SailingCode,
    string GuestName,
    int Guests,
    string? CabinClass);
