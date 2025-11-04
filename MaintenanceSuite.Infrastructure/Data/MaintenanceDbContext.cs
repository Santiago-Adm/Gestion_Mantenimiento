using MaintenanceSuite.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;

namespace MaintenanceSuite.Infrastructure.Data;

public class MaintenanceDbContext : IdentityDbContext<IdentityUser>
{
    public MaintenanceDbContext(DbContextOptions<MaintenanceDbContext> options) : base(options)
    {
    }

    public DbSet<Mototaxi> Mototaxis => Set<Mototaxi>();
    public DbSet<Propietario> Propietarios => Set<Propietario>();
    public DbSet<Mantenimiento> Mantenimientos => Set<Mantenimiento>();
    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
    public DbSet<Reporte> Reportes => Set<Reporte>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Mototaxi>(entity =>
        {
            entity.HasIndex(e => e.Placa).IsUnique();
            
            entity.Property(e => e.Kilometraje)
                  .HasPrecision(10, 2);
            
            entity.HasOne(m => m.Propietario)
                  .WithMany(p => p.Mototaxis)
                  .HasForeignKey(m => m.PropietarioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Propietario>(entity =>
        {
            entity.HasIndex(e => e.DNI).IsUnique();
        });

        modelBuilder.Entity<Mantenimiento>(entity =>
        {
            entity.Property(e => e.Costo)
                  .HasPrecision(18, 2);

            entity.HasOne(m => m.Mototaxi)
                  .WithMany(mt => mt.Mantenimientos)
                  .HasForeignKey(m => m.MototaxiId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.Tecnico)
                  .WithMany(t => t.Mantenimientos)
                  .HasForeignKey(m => m.TecnicoId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tecnico>(entity =>
        {
            entity.HasIndex(e => e.DNI).IsUnique();
        });

        modelBuilder.Entity<Reporte>(entity =>
        {
            entity.Property(e => e.Fotos)
                  .HasConversion(
                      v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
                      v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null!)!,
                      new ValueComparer<List<string>>(
                          (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                          c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                          c => c.ToList()));

            entity.HasOne(r => r.Mototaxi)
                  .WithMany(m => m.Reportes)
                  .HasForeignKey(r => r.MototaxiId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.TecnicoAsignado)
                  .WithMany(t => t.ReportesAsignados)
                  .HasForeignKey(r => r.TecnicoAsignadoId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(r => r.Mantenimiento)
                  .WithOne(m => m.Reporte)
                  .HasForeignKey<Reporte>("MantenimientoId")
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}