using Darna.Models;

namespace Darna.ViewModels
{
    // Une carte de statistique (un chiffre + un libellé + une icône)
    public class StatItem
    {
        public string Label { get; set; } = "";
        public string Value { get; set; } = "";
        public string Icon { get; set; } = "bi-bar-chart";   // icône Bootstrap Icons
        public string Css { get; set; } = "";                // "", "warn" ou "danger"
    }

    // Tout ce que la page Dashboard affiche
    public class DashboardViewModel
    {
        public string Role { get; set; } = "";               // Admin, Owner ou Tenant
        public string FullName { get; set; } = "";
        public List<StatItem> Stats { get; set; } = new();
        public List<Notification> LatestNotifications { get; set; } = new();
        public List<Review> LatestReviews { get; set; } = new();

        // Répartition des notes 1 à 5 (Admin uniquement)
        public int[] RatingDistribution { get; set; } = new int[5];
    }

    // Une ligne de la liste des conversations
    public class ConversationItem
    {
        public string OtherUserId { get; set; } = "";
        public string OtherUserName { get; set; } = "";
        public string LastMessage { get; set; } = "";
        public DateTime LastDate { get; set; }
        public int UnreadCount { get; set; }
    }
}
