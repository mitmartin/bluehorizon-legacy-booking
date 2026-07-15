using BlueHorizon.LegacyBooking.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BlueHorizon.LegacyBooking.Data
{
    public interface IBookingRepository
    {
        Task<IEnumerable<Sailing>> GetSailingsAsync();

        Task<Sailing> GetSailingAsync(string code);

        Task<IEnumerable<Booking>> GetBookingsAsync();

        Task<Booking> GetBookingAsync(string confirmationNumber);

        Task<Booking> CreateBookingAsync(BookingRequest request);
    }
}
