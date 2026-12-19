using Darna.Data;
using Darna.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Darna.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Envoyer une notification à un utilisateur
        public async Task NotifyAsync(string userId, string text, string? link = null)
        {
            _context.Notifications.Add(new Notification
            {
                UserId = userId,
                Text = text,
                Link = link
            });
            await _context.SaveChangesAsync();
        }

        // Envoyer une notification à tous les utilisateurs d'un rôle (ex : tous les Admin)
        public async Task NotifyRoleAsync(string role, string text, string? link = null)
        {
            var users = await _userManager.GetUsersInRoleAsync(role);
            foreach (var u in users)
            {
                _context.Notifications.Add(new Notification { UserId = u.Id, Text = text, Link = link });
            }
            await _context.SaveChangesAsync();
        }

        // Nombre de notifications non lues (pour la cloche)
        public Task<int> CountUnreadAsync(string userId)
        {
            return _context.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
        }
    }
}
