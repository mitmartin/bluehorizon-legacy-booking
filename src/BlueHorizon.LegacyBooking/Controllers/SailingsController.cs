using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BlueHorizon.LegacyBooking.Data;
using BlueHorizon.LegacyBooking.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlueHorizon.LegacyBooking.Controllers
{
    // MODERNIZED from System.Web.Http.ApiController:
    //  - ControllerBase + [ApiController] + attribute routing (was ApiController with [Route])
    //  - constructor-injected IBookingRepository (was newed-up per request)
    //  - async actions
    [ApiController]
    [Route("api/sailings")]
    public sealed class SailingsController : ControllerBase
    {
        private readonly IBookingRepository _repository;

        public SailingsController(IBookingRepository repository) => _repository = repository;

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Sailing>>> Get(CancellationToken ct)
            => Ok(await _repository.GetSailingsAsync(ct));

        [HttpGet("{code}")]
        public async Task<ActionResult<Sailing>> Get(string code, CancellationToken ct)
        {
            var sailing = await _repository.GetSailingAsync(code, ct);
            return sailing is null ? NotFound() : Ok(sailing);
        }
    }
}
