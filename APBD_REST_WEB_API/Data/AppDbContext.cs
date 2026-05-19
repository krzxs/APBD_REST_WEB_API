using APBD_REST_WEB_API.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD_REST_WEB_API.Data;

public class AppDbContext : DbContext
{
    public DbSet<PC> PCs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PC>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Weight)
                .HasColumnType("float(5)")
                .IsRequired();

            entity.Property(e => e.Warranty)
                .HasColumnType("int")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .IsRequired();

            entity.Property(e => e.Stock)
                .HasColumnType("int")
                .IsRequired();

            entity.ToTable("PCs");
        });

        modelBuilder.Entity<Component>(entity =>
        {
            entity.HasKey(e => e.Code);
            entity.Property(c => c.Code)
                .HasColumnType("char(10)")
                .HasMaxLength(10)
                .IsFixedLength()
                .IsRequired();

            entity.Property(c => c.Name)
                .HasColumnType("nvarchar(300)")
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(c => c.Description)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            entity.HasOne(c => c.ComponentManufacturer)
                .WithMany(m => m.Components)
                .HasForeignKey(c => c.ComponentManufacturersId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.ComponentType)
                .WithMany(t => t.Components)
                .HasForeignKey(c => c.ComponentTypesId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable("Components");
        });

        modelBuilder.Entity<ComponentType>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id)
                .ValueGeneratedOnAdd();

            entity.Property(t => t.Abbreviation)
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(t => t.Name)
                .HasColumnType("nvarchar(150)")
                .HasMaxLength(150)
                .IsRequired();

            entity.ToTable("ComponentTypes");
        });

        modelBuilder.Entity<ComponentManufacturer>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Id)
                .ValueGeneratedOnAdd();

            entity.Property(m => m.Abbreviation)
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(m => m.FullName)
                .HasColumnType("nvarchar(300)")
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(m => m.FoundationDate)
                .HasColumnType("date")
                .IsRequired();

            entity.ToTable("ComponentManufacturers");
        });

        modelBuilder.Entity<PCComponent>(entity =>
        {
            entity.HasKey(pc => new { pc.PCId, pc.ComponentCode });

            entity.Property(pc => pc.ComponentCode)
                .HasColumnType("char(10)")
                .HasMaxLength(10)
                .IsFixedLength()
                .IsRequired();

            entity.Property(pc => pc.Amount)
                .HasColumnType("int")
                .IsRequired();

            entity.HasOne(pc => pc.PC)
                .WithMany(p => p.PCComponents)
                .HasForeignKey(pc => pc.PCId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pc => pc.Component)
                .WithMany(c => c.PCComponents)
                .HasForeignKey(pc => pc.ComponentCode)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable("PCComponents");
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "AMD",
                FullName = "Advanced Micro Devices",
                FoundationDate = new DateOnly(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "NV",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateOnly(1993, 4, 5)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "COR",
                FullName = "Corsair Gaming Inc.",
                FoundationDate = new DateOnly(1994, 1, 1)
            }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "CPU0000001",
                Name = "Ryzen 7 7800X3D",
                Description = "8-core gaming processor",
                ComponentManufacturersId = 1,
                ComponentTypesId = 1
            },
            new Component
            {
                Code = "GPU0000001",
                Name = "RTX 4080 Super",
                Description = "High-end gaming graphics card",
                ComponentManufacturersId = 2,
                ComponentTypesId = 2
            },
            new Component
            {
                Code = "RAM0000001",
                Name = "Corsair Vengeance DDR5 16GB",
                Description = "DDR5 RAM module 16GB",
                ComponentManufacturersId = 3,
                ComponentTypesId = 3
            }
        );

        modelBuilder.Entity<PC>().HasData(
            new PC
            {
                Id = 1,
                Name = "Gaming Beast X",
                Weight = 12.5,
                Warranty = 36,
                CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0),
                Stock = 5
            },
            new PC
            {
                Id = 2,
                Name = "Office X",
                Weight = 4.2,
                Warranty = 24,
                CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0),
                Stock = 12
            },
            new PC
            {
                Id = 3,
                Name = "Workstation X",
                Weight = 15.0,
                Warranty = 48,
                CreatedAt = new DateTime(2026, 3, 1, 10, 0, 0),
                Stock = 3
            }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "RAM0000001", Amount = 2 },
            new PCComponent { PCId = 2, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "RAM0000001", Amount = 1 },
            new PCComponent { PCId = 3, ComponentCode = "GPU0000001", Amount = 2 }
        );
    }
}