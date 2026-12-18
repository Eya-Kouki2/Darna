namespace Darna.Services
{
    // Service réutilisable par TOUS les membres de l'équipe.
    // Exemple (Personne 3) : await _notif.NotifyAsync(locataireId, "Votre réservation est acceptée", "/Reservations");
    public interface INotificationService
    {
        Task NotifyAsync(string userId, string text, string? link = null);
        Task NotifyRoleAsync(string role, string text, string? link = null);
        Task<int> CountUnreadAsync(string userId);
    }
}
