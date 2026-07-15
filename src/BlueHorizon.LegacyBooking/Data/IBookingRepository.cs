using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BlueHorizon.LegacyBooking.Models;

namespace BlueHorizon.LegacyBooking.Data
{
    // MODERNIZED: new abstraction so controllers depend on an interface (DI + testability)
    // instead of newing up the concrete repository. Methods are async.
    public interface IBookingRepository
    {
        Task<IReadOnlyList<Sailing>> GetSailingsAsync(CancellationToken ct = default);
        Task<Sailing?> GetSailingAsync(string code, CancellationToken ct = default);
        Task<IReadOnlyList<Booking>> GetBookingsAsync(CancellationToken ct = default);
        Task<Booking?> GetBookingAsync(string confirmationNumber, CancellationToken ct = default);
        Task<Booking> CreateBookingAsync(BookingRequest request, CancellationToken ct = default);
    }
}
