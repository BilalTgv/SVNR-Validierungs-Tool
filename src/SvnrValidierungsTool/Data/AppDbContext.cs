using Microsoft.EntityFrameworkCore;
using SvnrValidierungsTool.Models;

namespace SvnrValidierungsTool.Data;

/// <summary>
/// Datenbank-Kontext (Entity Framework Core) für die SQLite-Datenbank.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<SvnrPruefung> SvnrPruefungen => Set<SvnrPruefung>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SvnrPruefung>(entity =>
        {
            entity.ToTable("SvnrPruefungen");

            // Index für die Sortierung "neueste zuerst" in der Historie
            entity.HasIndex(p => p.ValidiertAm);
        });
    }

    /// <summary>
    /// Setzt die Zeitstempel ErstelltAm / GeaendertAm automatisch
    /// (entspricht created_at / updated_at in anderen Frameworks).
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ZeitstempelSetzen();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ZeitstempelSetzen();
        return base.SaveChanges();
    }

    private void ZeitstempelSetzen()
    {
        var jetzt = DateTime.Now;

        foreach (var eintrag in ChangeTracker.Entries<SvnrPruefung>())
        {
            if (eintrag.State == EntityState.Added)
            {
                eintrag.Entity.ErstelltAm = jetzt;
                eintrag.Entity.GeaendertAm = jetzt;
            }
            else if (eintrag.State == EntityState.Modified)
            {
                eintrag.Entity.GeaendertAm = jetzt;
            }
        }
    }
}
