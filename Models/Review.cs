using System.ComponentModel.DataAnnotations;

namespace Darna.Models
{
    // Un avis laissé par un locataire sur un logement
    public class Review
    {
        public int Id { get; set; }

        // Le logement concerné
        public int PropertyId { get; set; }
        public Property? Property { get; set; }

        // L'auteur de l'avis (un utilisateur Identity)
        public string AuthorId { get; set; } = "";
        public ApplicationUser? Author { get; set; }

        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Le commentaire est obligatoire")]
        [StringLength(1000)]
        public string Comment { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Modération
        public bool IsReported { get; set; } = false;   // signalé par un utilisateur ?
        [StringLength(300)]
        public string? ReportReason { get; set; }        // motif du signalement
        public bool IsHidden { get; set; } = false;     // masqué par l'admin ?
    }
}
