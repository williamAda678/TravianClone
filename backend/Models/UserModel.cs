using System;

namespace backend.Models;

public class UserModel
{
    public Guid Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    // Navigation
    public ICollection<VillageModel> Villages { get; set; } = [];
}
