using System.ComponentModel.DataAnnotations;

namespace Darna.Models
{
    // Un message entre deux utilisateurs (propriétaire <-> locataire) → table "Messages"
    public class Message
    {
        public int Id { get; set; }                      // clé primaire (PK)

        public string SenderId { get; set; } = "";       // clé étrangère (FK) → qui envoie
        public ApplicationUser? Sender { get; set; }     // navigation → l'expéditeur complet

        public string ReceiverId { get; set; } = "";     // clé étrangère (FK) → qui reçoit
        public ApplicationUser? Receiver { get; set; }   // navigation → le destinataire complet
        // ⚠ 2 liens vers la même table Users → Restrict dans le DbContext

        [Required(ErrorMessage = "Le message est vide")] // obligatoire
        [StringLength(2000)]                             // 2000 caractères max
        public string Content { get; set; } = "";        // le texte du message

        public DateTime SentAt { get; set; } = DateTime.Now;   // date d'envoi (automatique)
        public bool IsRead { get; set; } = false;        // lu par le destinataire ? (oui / non)
    }
}