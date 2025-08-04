using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Projet_Notre_Resto.Models
{
    public class CommandeArticle
    {
        public int Id { get; set; }
        public float Prix { get; set; }

        // Clé étrangère pour Article
        [ForeignKey("Article")]
        public int ArticleId { get; set; }
        [JsonIgnore]

        public Article Article { get; set; }

        // Clé étrangère pour Commande
        [ForeignKey("Commande")]
        public int CommandeId { get; set; }
        [JsonIgnore]
        public Commande Commande { get; set; }
    }
}
