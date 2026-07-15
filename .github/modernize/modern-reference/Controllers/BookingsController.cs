using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BlueHorizon.LegacyBooking.Data;
using BlueHorizon.LegacyBooking.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlueHorizon.LegacyBooking.Controllers
{
    // MODERNIZED from System.Web.Http.ApiController:
    //  - ControllerBase + [ApiController], async actions, injected repository
    //  - ProblemDetails validation (ValidationProblem) replaces BadRequest("...") strings
    //  - CreatedAtAction replaces Created("/api/bookings/..." )
    [ApiController]
    [Route("api/bookings")]
    public sealed class BookingsController : ControllerBase
    {
        private readonly IBookingRepository _repository;

        public BookingsController(IBookingRepository repository) => _repository = repository;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Booking>>> Get(CancellationToken ct)
            => Ok(await _repository.GetBookingsAsync(ct));

        [HttpGet("{confirmationNumber}")]
        public async Task<ActionResult<Booking>> Get(string confirmationNumber, CancellationToken ct)
        {
            var booking = await _repository.GetBookingAsync(confirmationNumber, ct);
            return booking is null ? NotFound() : Ok(booking);
        }

        [HttpPost]
        public async Task<ActionResult<Booking>> Post([FromBody] BookingRequest request, CancellationToken ct)
        {
            if (request is null || string.IsNullOrWhiteSpace(request.SailingCode) || request.Guests < 1)
            {
                return ValidationProblem("A sailing code and at least one guest are required.");
            }

            try
            {
                var booking = await _repository.CreateBookingAsync(request, ct);
                return CreatedAtAction(nameof(Get), new { confirmationNumber = booking.ConfirmationNumber }, booking);
            }
            catch (InvalidOperationException ex)
            {
                return ValidationProblem(ex.Message);
            }
        }
    }
}
