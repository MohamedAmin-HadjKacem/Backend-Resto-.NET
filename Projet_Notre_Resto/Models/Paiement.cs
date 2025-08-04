using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projet_Notre_Resto.Models
{
    [Table("Paiement")]
    public class Paiement
    {
        [Key]
        public int Id { get; set; }

        public decimal Montant { get; set; }
        public string ModePaiement { get; set; } // Espèces, Carte bancaire, Virement, Chèque

        // Relation avec Commande (un paiement est lié à une commande)
        public int? CommandeId { get; set; }
        public Commande Commande { get; set; }
    }
}
