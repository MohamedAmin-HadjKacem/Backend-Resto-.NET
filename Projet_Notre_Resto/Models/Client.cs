using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projet_Notre_Resto.Models
{
    [Table("Client")]
    public class Client
    {
        [Key]
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string Adresse { get; set; }

        // Relation avec Commande (un client peut avoir plusieurs commandes)
        public ICollection<Commande> Commandes { get; set; } = new List<Commande>();

        // Relation avec Panier (un client peut avoir plusieurs paniers)
    }
}
