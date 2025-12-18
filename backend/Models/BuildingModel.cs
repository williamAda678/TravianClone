using System;

namespace backend.Models;

public class BuildingModel
{
    public Guid Id { get; set; }
    public Guid VillageId { get; set; }
    public BuildingTypeEnum BuildingType { get; set; }
    public int Level { get; set; }

    // Navigation
    public VillageModel Village { get; set; } = null!;
}
