using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class GestionEmpDbContext : DbContext
    {
        public DbSet<Employe> Employes { get; set; } = null!;
        public DbSet<Departement> Departements { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employe>()
                .HasIndex(e => e.Telephone)
                .IsUnique();
            modelBuilder.Entity<Departement>()
                .HasIndex(d => d.Name)    
                .IsUnique();
                
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configuration de la chaîne de connexion PostgreSQL
            optionsBuilder.UseNpgsql(
                "Host=127.0.0.1;Port=5432;Database=gestion_employe;Username=postgres;Password=fadil2006;Include Error Detail=true"
            );
        }
    }
}
