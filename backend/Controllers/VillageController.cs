using backend.Interface;
using backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VillageController(IVillageService context) : ControllerBase
    {

        private readonly IVillageService _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAllVillage()
        {
            var village = await _context.GetAllVillage();
            return Ok(village);
        }
        // GET: api/village/{villageId}
        [HttpGet("{villageId}")]
        public async Task<IActionResult> GetVillage(Guid villageId)
        {
            throw new NotImplementedException();
        }

        // POST: api/village/{villageId}/upgrade-building
        [HttpPost("{villageId}/upgrade-building")]
        public async Task<IActionResult> UpgradeBuilding(Guid villageId, [FromBody] BuildingTypeEnum buildingType)
        {
            throw new NotImplementedException();
        }

        // POST: api/village/{villageId}/train-troops
        [HttpPost("{villageId}/train-troops")]
        public async Task<IActionResult> TrainTroops(Guid villageId, [FromBody] TrainTroopRequest request)
        {

            throw new NotImplementedException();
        }
    }
}
