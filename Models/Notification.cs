using System.ComponentModel.DataAnnotations;

namespace Darna.Models
{
    // Une notification affichée à un utilisateur → table "Notifications"
    public class Notification
    {
        public int Id { get; set; }                      // clé primaire (PK)

        public string UserId { get; set; } = "";         // clé étrangère (FK) → à qui elle est destinée
        public ApplicationUser? User { get; set; }       // navigation → l'utilisateur complet

        [Required, StringLength(300)]                    // obligatoire, 300 caractères max
        public string Text { get; set; } = "";           // le texte affiché ("Nouveau message de Sara")

        [StringLength(300)]
        public string? Link { get; set; }                // page à ouvrir au clic (? = facultatif)

        public bool IsRead { get; set; } = false;        // lue ? (oui / non)
        public DateTime CreatedAt { get; set; } = DateTime.Now;   // date de création (automatique)
    }
}