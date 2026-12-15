using EtteremBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace EtteremBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();

            modelBuilder.Entity<Guest>().HasIndex(g => g.UserId).IsUnique();
            modelBuilder.Entity<Section>().HasIndex(s => s.Name).IsUnique();
            modelBuilder.Entity<RestaurantTable>().HasIndex(t => t.TableNumber).IsUnique();

            modelBuilder.Entity<TableGroup>()
                .HasMany(g => g.Tables)
                .WithMany(t => t.Groups);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Table)
                .WithMany(t => t.Reservations)
                .HasForeignKey(r => r.TableId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.TableGroup)
                .WithMany(g => g.Reservations)
                .HasForeignKey(r => r.TableGroupId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Reservation_TableOrGroup",
                    "(TableId IS NULL) <> (TableGroupId IS NULL)"));
        }
    }
}
