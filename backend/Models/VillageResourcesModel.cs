using System;
using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class VillageResourcesModel
{
    [Key]
    public Guid VillageId { get; set; }

    public int Wood { get; set; }
    public int Clay { get; set; }
    public int Iron { get; set; }
    public int Crop { get; set; }
    public DateTime LastUpdatedAt { get; set; }

    // Navigation
    public VillageModel Village { get; set; } = null!;
}
