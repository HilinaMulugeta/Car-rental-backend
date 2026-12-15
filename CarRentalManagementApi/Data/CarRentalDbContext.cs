using CarRentalManagementApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CarRentalManagementApi.Data;

public class CarRentalDbContext : DbContext
{
    public CarRentalDbContext(DbContextOptions<CarRentalDbContext> options) : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<RentalAgency> RentalAgencies => Set<RentalAgency>();
    public DbSet<Renter> Renters => Set<Renter>();
    public DbSet<Rent> Rents => Set<Rent>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var utcDateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v.ToUniversalTime(), DateTimeKind.Utc),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        modelBuilder.Entity<RentalAgency>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired().HasMaxLength(150);
            entity.Property(a => a.Address).IsRequired().HasMaxLength(250);
            entity.Property(a => a.PhoneNumber).IsRequired().HasMaxLength(30);
            entity.Property(a => a.Email).IsRequired().HasMaxLength(150);
            entity.Property(a => a.OwnerName).IsRequired().HasMaxLength(150);
            entity.Property(a => a.OwnerAddress).IsRequired().HasMaxLength(250);

            entity.HasIndex(a => a.Email).IsUnique();
        });

        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Brand).IsRequired().HasMaxLength(100);
            entity.Property(v => v.Model).IsRequired().HasMaxLength(100);
            entity.Property(v => v.Year).IsRequired();
            entity.Property(v => v.LicensePlate).IsRequired().HasMaxLength(30);
            entity.Property(v => v.Color).IsRequired().HasMaxLength(50);
            entity.Property(v => v.PricePerDay).HasPrecision(18, 2);
            entity.Property(v => v.IsAvailable).HasDefaultValue(true);

            entity.HasIndex(v => v.LicensePlate).IsUnique();

            entity.HasOne(v => v.RentalAgency)
                .WithMany(a => a.Vehicles)
                .HasForeignKey(v => v.RentalAgencyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Renter>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(r => r.LastName).IsRequired().HasMaxLength(100);
            entity.Property(r => r.Address).IsRequired().HasMaxLength(250);
            entity.Property(r => r.PhoneNumber).IsRequired().HasMaxLength(30);
            entity.Property(r => r.Email).IsRequired().HasMaxLength(150);
            entity.Property(r => r.NationalID).IsRequired();

            entity.HasIndex(r => r.Email).IsUnique();
            entity.HasIndex(r => r.NationalID).IsUnique();
        });

        modelBuilder.Entity<Rent>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.StartDate).HasConversion(utcDateTimeConverter).IsRequired();
            entity.Property(r => r.EndDate).HasConversion(utcDateTimeConverter).IsRequired();
            entity.Property(r => r.TotalPrice).HasPrecision(18, 2);
            entity.Property(r => r.RentalStatus)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.HasOne(r => r.Vehicle)
                .WithMany(v => v.Rents)
                .HasForeignKey(r => r.VehicleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.RentalAgency)
                .WithMany(a => a.Rents)
                .HasForeignKey(r => r.RentalAgencyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Renter)
                .WithMany(rn => rn.Rents)
                .HasForeignKey(r => r.RenterId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Username).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).IsRequired().HasMaxLength(30);
            entity.Property(u => u.CreatedAt).HasConversion(utcDateTimeConverter);

            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasOne(u => u.RentalAgency)
                .WithMany()
                .HasForeignKey(u => u.RentalAgencyId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(u => u.Renter)
                .WithMany()
                .HasForeignKey(u => u.RenterId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
