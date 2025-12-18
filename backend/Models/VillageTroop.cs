using System;

namespace backend.Models;

public class VillageTroop
{
    public Guid VillageId { get; set; }
    public int TroopTypeId { get; set; }
    public int Amount { get; set; }

    // Navigation
    public VillageModel Village { get; set; } = null!;
    public TroopTypeModel TroopType { get; set; } = null!;
}
