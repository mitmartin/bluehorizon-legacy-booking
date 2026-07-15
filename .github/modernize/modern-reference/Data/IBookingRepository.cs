using BlueHorizon.BookingApi.Models;

namespace BlueHorizon.BookingApi.Data;

// Modernized: async interface enables DI + testing (legacy used a concrete class newed-up per controller).
public interface IBookingRepository
{
    Task<IReadOnlyList<Sailing>> GetSailingsAsync(CancellationToken ct = default);
    Task<Sailing?> GetSailingAsync(string code, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetBookingsAsync(CancellationToken ct = default);
    Task<Booking?> GetBookingAsync(string confirmationNumber, CancellationToken ct = default);
    Task<Booking> CreateBookingAsync(BookingRequest request, CancellationToken ct = default);
}
