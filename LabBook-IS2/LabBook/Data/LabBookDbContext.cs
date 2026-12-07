using LabBook.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabBook.Data;

public class LabBookDbContext(DbContextOptions<LabBookDbContext> options) : DbContext(options)
{
    public DbSet<Laboratory> Laboratories => Set<Laboratory>();
    public DbSet<EquipmentCategory> Categories => Set<EquipmentCategory>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<EquipmentCategory>().HasIndex(x => x.Name).IsUnique();

        b.Entity<Equipment>(e =>
        {
            e.HasIndex(x => x.InventoryNumber).IsUnique();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Laboratory).WithMany(l => l.Equipment).HasForeignKey(x => x.LaboratoryId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Category).WithMany(c => c.Equipment).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<AppUser>(u =>
        {
            u.HasIndex(x => x.Email).IsUnique();
            u.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
        });

        b.Entity<Reservation>(r =>
        {
            r.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            // ore locale, fără fus orar (vezi README, limitări)
            r.Property(x => x.StartTime).HasColumnType("timestamp without time zone");
            r.Property(x => x.EndTime).HasColumnType("timestamp without time zone");
            r.HasIndex(x => new { x.EquipmentId, x.StartTime });
            r.HasOne(x => x.Equipment).WithMany(e => e.Reservations).HasForeignKey(x => x.EquipmentId).OnDelete(DeleteBehavior.Restrict);
            r.HasOne(x => x.User).WithMany(u => u.Reservations).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
