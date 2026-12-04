using MascotasCostaRica.Domain;
using Microsoft.EntityFrameworkCore;

namespace MascotasCostaRica.Infrastructure.Data;

public partial class ApplicationDbContext : DbContext
{
    // CURRENT_TIMESTAMP es valido tanto en SQL Server como en SQLite (usado en las pruebas)
    private const string FechaActualSql = "CURRENT_TIMESTAMP";

    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Duenno> Duennos { get; set; }

    public virtual DbSet<Mascota> Mascotas { get; set; }

    public virtual DbSet<Cita> Citas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Duenno>(entity =>
        {
            entity.ToTable("Duenno");

            entity.Property(e => e.Nombre).HasMaxLength(100);

            entity.Property(e => e.Telefono)
                .HasMaxLength(8)
                .IsFixedLength();

            entity.Property(e => e.FechaCreacion).HasDefaultValueSql(FechaActualSql);
        });

        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.ToTable("Mascota", tabla =>
                tabla.HasCheckConstraint("CK_Mascota_Edad", "[Edad] >= 0")); // Respaldo en BD de la regla de negocio

            entity.HasIndex(e => e.FkDuenno, "IX_Mascota_FKDuenno");

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Especie).HasMaxLength(50);
            entity.Property(e => e.FkDuenno).HasColumnName("FKDuenno");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql(FechaActualSql);

            // Restrict: no se puede eliminar un dueño que todavia tiene mascotas registradas
            entity.HasOne(d => d.FkDuennoNavigation)
                .WithMany(p => p.Mascotas)
                .HasForeignKey(d => d.FkDuenno)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cita>(entity =>
        {
            entity.ToTable("Cita");

            // Una mascota no puede tener dos citas en la misma fecha y hora
            entity.HasIndex(e => new { e.FkMascota, e.FechaHora }, "IX_Cita_FKMascota_FechaHora").IsUnique();

            entity.HasIndex(e => e.FechaHora, "IX_Cita_FechaHora");

            entity.Property(e => e.Motivo).HasMaxLength(250);
            entity.Property(e => e.FkMascota).HasColumnName("FKMascota");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql(FechaActualSql);

            // Cascade: al eliminar una mascota se elimina su historial de citas
            entity.HasOne(d => d.FkMascotaNavigation)
                .WithMany(p => p.Citas)
                .HasForeignKey(d => d.FkMascota)
                .OnDelete(DeleteBehavior.Cascade);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
