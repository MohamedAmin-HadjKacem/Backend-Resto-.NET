using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projet_Notre_Resto.Models
{
    [Table("Categorie")]
    public class Categorie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)] // Limite la longueur à 100 caractères
        public string Nom { get; set; }

        public string Description { get; set; }
        public string? ImageSrc { get; set; }

        // Relation avec Article (une catégorie peut avoir plusieurs articles)
        public ICollection<Article> Articles { get; set; } = new List<Article>();
        // Relation avec Menu (Une Categorie peut avoir plusieurs Menus)
    }
}
