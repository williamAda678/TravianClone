using System;
using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Interface;

public interface IVillageService
{

    Task<IEnumerable<VillageModel>> GetAllVillage();
    IActionResult GetVillage(Guid villageId);
    IActionResult UpgradeBuilding(Guid villageId, BuildingTypeEnum buildingType);
    IActionResult TrainTroops(Guid villageId, TrainTroopRequest request);
}
