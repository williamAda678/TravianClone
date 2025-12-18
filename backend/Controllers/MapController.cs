using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MapController : ControllerBase
    {
        // GET: api/map/nearby-villages/{villageId}?radius=5
        [HttpGet("nearby-villages/{villageId}")]
        public IActionResult GetNearbyVillages(Guid villageId, int radius)
        {
            throw new NotImplementedException();
        }

        // GET: api/map/village/{villageId}/details
        [HttpGet("village/{villageId}/details")]
        public IActionResult GetVillageDetails(Guid villageId)
        {
            throw new NotImplementedException();
        }
    }
}
