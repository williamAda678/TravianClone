using System;

namespace backend.Models;

public class BuildingQueueModel
{

    public Guid Id { get; set; }
    public Guid VillageId { get; set; }
    public BuildingTypeEnum BuildingType { get; set; }
    public int TargetLevel { get; set; }
    public DateTime FinishAt { get; set; }

    // Navigation
    public VillageModel Village { get; set; } = null!;
}
