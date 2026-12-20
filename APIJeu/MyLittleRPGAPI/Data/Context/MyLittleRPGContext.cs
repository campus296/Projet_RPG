using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Models;

namespace MyLittleRPG.Data.Context
{
    public class MyLittleRPGContext : DbContext
    {
        // Constructeur pour le contexte de la base de données
        public MyLittleRPGContext(
            DbContextOptions<MyLittleRPGContext> options)
            : base(options) { }

        public DbSet<Monster> Monster { get; set; }
        public DbSet<Tuile> Tile { get; set; }

        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet<Personnage> Personnages { get; set; }
        public DbSet<TuileDecouverte> TuilesDecouvertes { get; set; }
        public DbSet<InstanceMonster> InstanceMonsters { get; set; }
        public DbSet<Competence> Competences { get; set; }
        public DbSet<Quete> Quetes { get; set;  }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Appel de la méthode de configuration par défaut
            base.OnModelCreating(modelBuilder);

            // Configuration de la relation entre Utilisateur et Email pour garantir l'unicité de l'email
            modelBuilder.Entity<Utilisateur>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Configuration de la relation entre Utilisateur et Personnage
            modelBuilder.Entity<Utilisateur>()
                .HasOne(u => u.Personnage)
                .WithOne(p => p.Utilisateur)
                .HasForeignKey<Personnage>(p => p.UtilisateurId);

            // Configuration de la relation entre Personnage et TuileDecouverte
            modelBuilder.Entity<TuileDecouverte>(entity =>
            {
                entity.HasKey(td => new
                {
                    td.IdPersonnage,
                    td.PositionX,
                    td.PositionY
                });

                entity.HasOne(td => td.Personnage)
                    .WithMany()
                    .HasForeignKey(td => td.IdPersonnage)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(td => td.Tuile)
                    .WithMany()
                    .HasForeignKey(td => new
                    {
                        td.PositionX,
                        td.PositionY
                    });
            });

            // Configuration de la relation entre InstanceMonster et Tuile
            modelBuilder.Entity<InstanceMonster>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.HasOne(m => m.Monster)
                    .WithMany()
                    .HasForeignKey(m => m.MonsterId);

                entity.HasOne(m => m.Tuile)
                    .WithMany()
                    .HasForeignKey(m => new
                    {
                        m.PositionX,
                        m.PositionY
                    });

                entity.HasIndex(m => new
                {
                    m.PositionX,
                    m.PositionY
                }).IsUnique();
            });

            // Configuration de la relation entre Personnage et VilleDomicile (Tuile)
            modelBuilder.Entity<Personnage>()
                .HasOne(p => p.VilleDomicile)
                .WithMany()
                .HasForeignKey(p => new
                {
                    p.VilleDomicileX,
                    p.VilleDomicileY
                })
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration de la relation entre Personnage et Competence
            modelBuilder.Entity<Competence>()
                .HasMany(c => c.Personnages)
                .WithMany(p => p.Competences);

            // Configuration de la relation entre Personnage et Quetes
            modelBuilder.Entity<Quete>()
                .HasMany(c => c.Personnages)
                .WithMany(p => p.Quetes);

        }
    }
}