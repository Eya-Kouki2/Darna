using System.ComponentModel.DataAnnotations;

namespace Darna.Models
{
    // Un message privé entre deux utilisateurs (propriétaire <-> locataire)
    public class Message
    {
        public int Id { get; set; }

        public string SenderId { get; set; } = "";
        public ApplicationUser? Sender { get; set; }

        public string ReceiverId { get; set; } = "";
        public ApplicationUser? Receiver { get; set; }

        [Required(ErrorMessage = "Le message est vide")]
        [StringLength(2000)]
        public string Content { get; set; } = "";

        public DateTime SentAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
    }
}
