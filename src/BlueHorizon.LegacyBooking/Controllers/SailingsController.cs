using BlueHorizon.LegacyBooking.Data;
using BlueHorizon.LegacyBooking.Models;
using System.Collections.Generic;
using System.Web.Http;

namespace BlueHorizon.LegacyBooking.Controllers
{
    public class SailingsController : ApiController
    {
        private readonly LegacyBookingRepository _repository = new LegacyBookingRepository();

        [HttpGet]
        [Route("api/sailings")]
        public IEnumerable<Sailing> Get()
        {
            return _repository.GetSailings();
        }

        [HttpGet]
        [Route("api/sailings/{code}")]
        public IHttpActionResult Get(string code)
        {
            var sailing = _repository.GetSailing(code);
            if (sailing == null)
            {
                return NotFound();
            }

            return Ok(sailing);
        }
    }
}
