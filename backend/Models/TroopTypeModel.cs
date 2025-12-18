using System;

namespace backend.Models;

public class TroopTypeModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Attack { get; set; }
    public int Defense { get; set; }
    public float Speed { get; set; }
    public int CarryCapacity { get; set; }
    public int CropUpkeep { get; set; }

    // Navigation
    public ICollection<VillageTroop> VillageTroops { get; set; } = new List<VillageTroop>();
}
