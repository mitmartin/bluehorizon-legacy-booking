using BlueHorizon.LegacyBooking.Data;
using BlueHorizon.LegacyBooking.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace BlueHorizon.LegacyBooking.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingRepository _repository;

        public BookingsController(IBookingRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var bookings = await _repository.GetBookingsAsync();
            return Ok(bookings);
        }

        [HttpGet("{confirmationNumber}")]
        public async Task<IActionResult> Get(string confirmationNumber)
        {
            var booking = await _repository.GetBookingAsync(confirmationNumber);
            if (booking == null)
            {
                return NotFound();
            }

            return Ok(booking);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] BookingRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SailingCode) || request.Guests < 1)
            {
                return BadRequest("A sailing code and at least one guest are required.");
            }

            try
            {
                var booking = await _repository.CreateBookingAsync(request);
                return Created("/api/bookings/" + booking.ConfirmationNumber, booking);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
