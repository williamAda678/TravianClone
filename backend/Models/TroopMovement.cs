using System;

namespace backend.Models;

public class TroopMovementModel
{
    public Guid Id { get; set; }
    public Guid FromVillageId { get; set; }
    public Guid ToVillageId { get; set; }
    public DateTime ArrivalAt { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public VillageModel FromVillage { get; set; } = null!;
    public VillageModel ToVillage { get; set; } = null!;
}
