using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Projet_Notre_Resto.Models;

namespace MonResto.Data
{
    public class ProjetContext : IdentityDbContext<ApplicationUser>
    {
        public ProjetContext(DbContextOptions<ProjetContext> options) : base(options) { }

        public DbSet<Article> Articles { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<CommandeArticle> CommandeArticle { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relation Categorie → Article : une Categorie peut avoir plusieurs Articles
            modelBuilder.Entity<Article>()
                .HasOne(a => a.Categorie)
                .WithMany(c => c.Articles)
                .HasForeignKey(a => a.CategorieId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Commande → Client : une Commande appartient à un Client
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Client)
                .WithMany(cl => cl.Commandes)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Commande → Paiement : une Commande a un Paiement
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Paiement)
                .WithOne()
                .HasForeignKey<Paiement>(p => p.CommandeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<CommandeArticle>()
                .HasOne(ca => ca.Article)
                .WithMany(a => a.CommandeArticles)
                .HasForeignKey(ca => ca.ArticleId);

            modelBuilder.Entity<CommandeArticle>()
                .HasOne(ca => ca.Commande)
                .WithMany(c => c.CommandeArticles)
                .HasForeignKey(ca => ca.CommandeId);
        }
    }
}
