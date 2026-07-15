using KinologPlatform.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KinologPlatform.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Breeder> Breeders => Set<Breeder>();
    public DbSet<Litter> Litters => Set<Litter>();
    public DbSet<BreederBenefit> BreederBenefits => Set<BreederBenefit>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---- Breeder ----
        modelBuilder.Entity<Breeder>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.Email).IsRequired().HasMaxLength(200);
        });

        // ---- Litter ----
        modelBuilder.Entity<Litter>(l =>
        {
            l.HasKey(x => x.Id);
            l.Property(x => x.Breed).HasMaxLength(100);
            l.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            l.HasOne(x => x.Breeder)
                .WithMany(b => b.Litters)
                .HasForeignKey(x => x.BreederId)
                .OnDelete(DeleteBehavior.Restrict);

            l.HasIndex(x => new { x.BreederId, x.Status });
        });

        // ---- BreederBenefit: one-to-one, BreederId is both PK and FK ----
        modelBuilder.Entity<BreederBenefit>(bb =>
        {
            bb.HasKey(x => x.BreederId);

            bb.HasOne(x => x.Breeder)
                .WithOne(b => b.Benefit)
                .HasForeignKey<BreederBenefit>(x => x.BreederId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ---- AuditLog ----
        modelBuilder.Entity<AuditLog>(a =>
        {
            a.HasKey(x => x.Id);
            a.Property(x => x.Action).IsRequired().HasMaxLength(200);
        });

        // ---------------------------------------------------------------
        // Seed data. Значення DateTime мають бути статичними (не DateTime.Now),
        // інакше EF Core кожного разу генеруватиме нову "різницю" в моделі.
        // ---------------------------------------------------------------
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Breeder>().HasData(
            new Breeder { Id = 1, Name = "Тестовий заводчик Іванов", Email = "breeder1@example.com" },
            new Breeder { Id = 2, Name = "Заводчик Петренко", Email = "breeder2@example.com" }
        );

        modelBuilder.Entity<BreederBenefit>().HasData(
            new BreederBenefit { BreederId = 1, FreeLimit = 3, UsedCount = 0 },
            new BreederBenefit { BreederId = 2, FreeLimit = 3, UsedCount = 3 } // ліміт вже вичерпано - зручно для перевірки
        );

        modelBuilder.Entity<Litter>().HasData(
            new Litter { Id = 1, BreederId = 1, Status = LitterStatus.Draft, Breed = "Німецька вівчарка", PuppiesCount = 5, CreatedAt = seedDate },
            new Litter { Id = 2, BreederId = 1, Status = LitterStatus.Submitted, Breed = "Лабрадор ретривер", PuppiesCount = 6, CreatedAt = seedDate },
            new Litter { Id = 3, BreederId = 1, Status = LitterStatus.Approved, Breed = "Хаскі", PuppiesCount = 4, CreatedAt = seedDate },
            new Litter { Id = 4, BreederId = 1, Status = LitterStatus.Approved, Breed = "Джек-рассел-тер'єр", PuppiesCount = 3, CreatedAt = seedDate },
            new Litter { Id = 5, BreederId = 2, Status = LitterStatus.Approved, Breed = "Корги", PuppiesCount = 5, CreatedAt = seedDate }
        );
    }
}
