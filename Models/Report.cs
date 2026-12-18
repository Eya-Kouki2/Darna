namespace Darna.Models
{
    public class Report
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }          // annonce signalée
        public string ReporterId { get; set; } = ""; // id de l'utilisateur qui signale
        public string Reason { get; set; } = "";     // motif
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsTreated { get; set; } = false; // traité par l'admin ?
    }
}
