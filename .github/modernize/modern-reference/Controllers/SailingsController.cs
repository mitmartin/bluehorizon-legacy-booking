using BlueHorizon.BookingApi.Data;
using BlueHorizon.BookingApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlueHorizon.BookingApi.Controllers;

// Modernized from SailingsController: ControllerBase + [ApiController] + attribute routing,
// constructor-injected repository (was newed-up), async actions.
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
