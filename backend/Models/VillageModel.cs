using System;

namespace backend.Models;

public class VillageModel
{
    public Guid Id { get; set; }
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = null!;
    public int X { get; set; }
    public int Y { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public UserModel Owner { get; set; } = null!;
    public VillageResourcesModel Resources { get; set; } = null!;
    public ICollection<BuildingModel> Buildings { get; set; } = new List<BuildingModel>();
    public ICollection<BuildingQueueModel> BuildingQueues { get; set; } = new List<BuildingQueueModel>();
    public ICollection<VillageTroop> Troops { get; set; } = new List<VillageTroop>();
    public ICollection<TroopMovementModel> TroopMovementsFrom { get; set; } = new List<TroopMovementModel>();
    public ICollection<TroopMovementModel> TroopMovementsTo { get; set; } = new List<TroopMovementModel>();

}
