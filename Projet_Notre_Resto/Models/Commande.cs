using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projet_Notre_Resto.Models
{
    [Table("Commande")]
    public class Commande
    {
        [Key]
        public int Id { get; set; }
        public DateTime DateCommande { get; set; }
        public string Etat { get; set; } // En cours, Payé, Annulé, Livré

        // Relation avec Client (une commande appartient à un client)
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public int? PaiementId { get; set; }
        public Paiement Paiement { get; set; }

        public ICollection<CommandeArticle> CommandeArticles { get; set; }
    }
}
