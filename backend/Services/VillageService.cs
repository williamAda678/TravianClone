using System;
using backend.Data;
using backend.Interface;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class VillageService(AppDbContext context) : IVillageService
{
    private readonly AppDbContext _context = context;



    public async Task<IEnumerable<VillageModel>> GetAllVillage()
    {
        return await _context.Villages.ToListAsync();
    }

    public IActionResult GetVillage(Guid villageId)
    {
        throw new NotImplementedException();
    }

    public IActionResult TrainTroops(Guid villageId, TrainTroopRequest request)
    {
        throw new NotImplementedException();
    }

    public IActionResult UpgradeBuilding(Guid villageId, BuildingTypeEnum buildingType)
    {
        throw new NotImplementedException();
    }
}
