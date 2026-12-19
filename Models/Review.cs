using System.ComponentModel.DataAnnotations;   // pour [Required], [Range], [StringLength]

namespace Darna.Models
{
    // Un avis laissé par un locataire sur un logement → table "Reviews"
    public class Review
    {
        public int Id { get; set; }                      // clé primaire (PK) : numéro unique de l'avis

        public int PropertyId { get; set; }              // clé étrangère (FK) → sur quel logement
        public Property? Property { get; set; }          // navigation → le logement complet (avec .Include)

        public string AuthorId { get; set; } = "";       // clé étrangère (FK) → qui a écrit (Id Identity = texte)
        public ApplicationUser? Author { get; set; }     // navigation → l'utilisateur complet

        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5")]
        public int Rating { get; set; }                  // la note : de 1 à 5 étoiles

        [Required(ErrorMessage = "Le commentaire est obligatoire")]   // obligatoire
        [StringLength(1000)]                                           // 1000 caractères max
        public string Comment { get; set; } = "";        // le texte de l'avis

        public DateTime CreatedAt { get; set; } = DateTime.Now;   // date de création (remplie automatiquement)

        // ----- Modération -----
        public bool IsReported { get; set; } = false;    // signalé par un utilisateur ? (oui / non)

        [StringLength(300)]                              // 300 caractères max
        public string? ReportReason { get; set; }        // motif du signalement (? = peut être vide)

        public bool IsHidden { get; set; } = false;      // masqué par l'admin ? (oui / non)
    }
}