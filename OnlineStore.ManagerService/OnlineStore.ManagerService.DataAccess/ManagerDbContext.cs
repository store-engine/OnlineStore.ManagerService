using Microsoft.EntityFrameworkCore;
using OnlineStore.ManagerService.Models;

namespace OnlineStore.ManagerService.DataAccess;

public class ManagerDbContext : DbContext
{
    public ManagerDbContext(DbContextOptions<ManagerDbContext> options) : base(options)
    {
    }

    public DbSet<Shop> Shops { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Shop>()
            .HasOne(s => s.Owner)
            .WithMany(u => u.Shops)
            .HasForeignKey(s => s.OwnerId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Shops)
            .WithOne(s => s.Owner)
            .HasForeignKey(s => s.OwnerId);

        modelBuilder.Entity<ShopAccess>()
            .HasOne(sa => sa.Shop)
            .WithMany(s => s.Accesses)
            .HasForeignKey(sa => sa.ShopId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ShopAccess>()
            .HasOne(sa => sa.User)
            .WithMany(u => u.Accesses)
            .HasForeignKey(sa => sa.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}
