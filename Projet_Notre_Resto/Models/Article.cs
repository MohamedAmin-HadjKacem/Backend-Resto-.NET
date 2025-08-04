using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Projet_Notre_Resto.Models
{
    [Table("Article")]
    public class Article
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)] // Limite la longueur à 100 caractères
        public string Nom { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")] // Définit la précision pour SQL Server
        public decimal? PrixUnitaire { get; set; }
        // Relation avec Categorie
        [ForeignKey("Categorie")]
        public int CategorieId { get; set; }
        [JsonIgnore]
        public Categorie Categorie { get; set; }

        public ICollection<CommandeArticle> CommandeArticles { get; set; }
    }
}
