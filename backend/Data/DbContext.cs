using System;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
        : DbContext(options)
{

    public DbSet<UserModel> Users => Set<UserModel>();
    public DbSet<VillageModel> Villages => Set<VillageModel>();
    public DbSet<VillageResourcesModel> VillageResources => Set<VillageResourcesModel>();
    public DbSet<BuildingModel> Buildings => Set<BuildingModel>();
    public DbSet<BuildingQueueModel> BuildingQueues => Set<BuildingQueueModel>();
    public DbSet<TroopTypeModel> TroopTypes => Set<TroopTypeModel>();
    public DbSet<VillageTroop> VillageTroops => Set<VillageTroop>();
    public DbSet<TroopMovementModel> TroopMovements => Set<TroopMovementModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure explicit relationships for TroopMovementModel to avoid
        // ambiguous navigation mapping for the two VillageModel references.
        modelBuilder.Entity<TroopMovementModel>()
            .HasOne(t => t.FromVillage)
            .WithMany(v => v.TroopMovementsFrom)
            .HasForeignKey(t => t.FromVillageId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TroopMovementModel>()
            .HasOne(t => t.ToVillage)
            .WithMany(v => v.TroopMovementsTo)
            .HasForeignKey(t => t.ToVillageId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure composite primary key for the join entity VillageTroop
        modelBuilder.Entity<VillageTroop>()
            .HasKey(vt => new { vt.VillageId, vt.TroopTypeId });
    }
}
