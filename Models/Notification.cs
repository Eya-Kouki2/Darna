using System.ComponentModel.DataAnnotations;

namespace Darna.Models
{
    // Une notification affichée à un utilisateur (cloche dans la barre du haut)
    public class Notification
    {
        public int Id { get; set; }

        // Le destinataire
        public string UserId { get; set; } = "";
        public ApplicationUser? User { get; set; }

        [Required, StringLength(300)]
        public string Text { get; set; } = "";

        // Page à ouvrir quand on clique (facultatif)
        [StringLength(300)]
        public string? Link { get; set; }

        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
