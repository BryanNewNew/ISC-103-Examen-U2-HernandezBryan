using CalculadoraRpn.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Database;

public class CalculadoraDbContext : DbContext
{
    public CalculadoraDbContext(DbContextOptions<CalculadoraDbContext> options)
        : base(options)
    {
    }

    public DbSet<OperacionEntity> Operaciones => Set<OperacionEntity>();
    public DbSet<PasoEntity> Pasos => Set<PasoEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OperacionEntity>(entity =>
        {
            entity.Property(o => o.Expresion)
                  .IsRequired()
                  .HasMaxLength(200);

            entity.HasMany(o => o.Pasos)
                  .WithOne(p => p.Operacion)
                  .HasForeignKey(p => p.OperacionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PasoEntity>(entity =>
        {
            entity.Property(p => p.Token)
                  .IsRequired();

            entity.Property(p => p.PilaDespues)
                  .IsRequired();
        });
    }
}
