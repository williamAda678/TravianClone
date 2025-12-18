using System;
using backend.Models;

namespace backend.Data;

public static class DbInitializer
{
    public static void SeedDataBase(AppDbContext context)
    {


        // Ensure database is created
        context.Database.EnsureCreated();

        // Check if data already exists
        if (context.Users.Any()) return;

        // 1. Create Troop Types
        var infantry = new TroopTypeModel { Id = 1, Name = "Infantry", Attack = 10, Defense = 5, Speed = 1f, CarryCapacity = 50, CropUpkeep = 1 };
        var cavalry = new TroopTypeModel { Id = 2, Name = "Cavalry", Attack = 20, Defense = 10, Speed = 2f, CarryCapacity = 100, CropUpkeep = 2 };
        var archer = new TroopTypeModel { Id = 3, Name = "Archer", Attack = 15, Defense = 3, Speed = 1.5f, CarryCapacity = 30, CropUpkeep = 1 };

        context.TroopTypes.AddRange(infantry, cavalry, archer);

        // 2. Create a test user
        var userId = Guid.NewGuid();
        var villageId = Guid.NewGuid();

        string HashPassword(string password)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        var user = new UserModel
        {
            Id = userId,
            Username = "Player1",
            Email = "player1@example.com",
            PasswordHash = HashPassword("password123"),
            CreatedAt = DateTime.UtcNow
        };
        context.Users.Add(user);

        // 3. Create a village
        var village = new VillageModel
        {
            Id = villageId,
            OwnerId = userId,
            Name = "FirstVillage",
            X = 0,
            Y = 0,
            CreatedAt = DateTime.UtcNow
        };
        context.Villages.Add(village);

        // 4. Create village resources
        var resources = new VillageResourcesModel
        {
            VillageId = villageId,
            Wood = 500,
            Clay = 500,
            Iron = 500,
            Crop = 500,
            LastUpdatedAt = DateTime.UtcNow
        };
        context.VillageResources.Add(resources);

        // 5. Create default buildings
        var buildings = new List<BuildingModel>
        {
            new BuildingModel { Id = Guid.NewGuid(), VillageId = villageId, BuildingType = BuildingTypeEnum.Woodcutter, Level = 1 },
            new BuildingModel { Id = Guid.NewGuid(), VillageId = villageId, BuildingType = BuildingTypeEnum.ClayPit, Level = 1 },
            new BuildingModel { Id = Guid.NewGuid(), VillageId = villageId, BuildingType = BuildingTypeEnum.IronMine, Level = 1 },
            new BuildingModel { Id = Guid.NewGuid(), VillageId = villageId, BuildingType = BuildingTypeEnum.Farm, Level = 1 },
            new BuildingModel { Id = Guid.NewGuid(), VillageId = villageId, BuildingType = BuildingTypeEnum.Barracks, Level = 1 }
        };
        context.Buildings.AddRange(buildings);

        // 6. Add initial troops
        var troops = new List<VillageTroop>
        {
            new VillageTroop { VillageId = villageId, TroopTypeId = infantry.Id, Amount = 10 },
            new VillageTroop { VillageId = villageId, TroopTypeId = cavalry.Id, Amount = 5 },
            new VillageTroop { VillageId = villageId, TroopTypeId = archer.Id, Amount = 5 }
        };
        context.VillageTroops.AddRange(troops);

        // Save all changes
        context.SaveChanges();

    }
}
