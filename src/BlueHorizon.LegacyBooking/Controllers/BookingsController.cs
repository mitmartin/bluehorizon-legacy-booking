using BlueHorizon.LegacyBooking.Data;
using BlueHorizon.LegacyBooking.Models;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace BlueHorizon.LegacyBooking.Controllers
{
    public class BookingsController : ApiController
    {
        private readonly LegacyBookingRepository _repository = new LegacyBookingRepository();

        [HttpGet]
        [Route("api/bookings")]
        public IEnumerable<Booking> Get()
        {
            return _repository.GetBookings();
        }

        [HttpGet]
        [Route("api/bookings/{confirmationNumber}")]
        public IHttpActionResult Get(string confirmationNumber)
        {
            var booking = _repository.GetBooking(confirmationNumber);
            if (booking == null)
            {
                return NotFound();
            }

            return Ok(booking);
        }

        [HttpPost]
        [Route("api/bookings")]
        public IHttpActionResult Post(BookingRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SailingCode) || request.Guests < 1)
            {
                return BadRequest("A sailing code and at least one guest are required.");
            }

            try
            {
                var booking = _repository.CreateBooking(request);
                return Created("/api/bookings/" + booking.ConfirmationNumber, booking);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
