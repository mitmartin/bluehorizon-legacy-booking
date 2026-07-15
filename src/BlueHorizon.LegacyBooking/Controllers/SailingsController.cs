using BlueHorizon.LegacyBooking.Data;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BlueHorizon.LegacyBooking.Controllers
{
    [ApiController]
    [Route("api/sailings")]
    public class SailingsController : ControllerBase
    {
        private readonly IBookingRepository _repository;

        public SailingsController(IBookingRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var sailings = await _repository.GetSailingsAsync();
            return Ok(sailings);
        }

        [HttpGet("{code}")]
        public async Task<IActionResult> Get(string code)
        {
            var sailing = await _repository.GetSailingAsync(code);
            if (sailing == null)
            {
                return NotFound();
            }

            return Ok(sailing);
        }
    }
}
