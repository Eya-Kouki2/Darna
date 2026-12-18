using Darna.Data;
using Darna.Models;
using Darna.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Darna.Controllers
{
    // Tableau de bord : une seule page, mais un contenu différent selon le rôle
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // /Dashboard
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var me = user.Id;

            var vm = new DashboardViewModel { FullName = user.FullName };

            // Chiffres communs à tout le monde
            int unreadNotifs = await _context.Notifications.CountAsync(n => n.UserId == me && !n.IsRead);
            int unreadMessages = await _context.Messages.CountAsync(m => m.ReceiverId == me && !m.IsRead);

            if (User.IsInRole("Admin"))
            {
                vm.Role = "Admin";

                var owners = await _userManager.GetUsersInRoleAsync("Owner");
                var tenants = await _userManager.GetUsersInRoleAsync("Tenant");
                var visible = _context.Reviews.Where(r => !r.IsHidden);
                double avg = await visible.AnyAsync() ? await visible.AverageAsync(r => r.Rating) : 0;

                vm.Stats = new List<StatItem>
                {
                    new() { Label = "Utilisateurs", Value = (await _context.Users.CountAsync()).ToString(), Icon = "bi-people" },
                    new() { Label = "Propriétaires", Value = owners.Count.ToString(), Icon = "bi-person-badge" },
                    new() { Label = "Locataires", Value = tenants.Count.ToString(), Icon = "bi-person" },
                    new() { Label = "Logements", Value = (await _context.Properties.CountAsync()).ToString(), Icon = "bi-house-door" },
                    new() { Label = "Avis publiés", Value = (await visible.CountAsync()).ToString(), Icon = "bi-star" },
                    new() { Label = "Note moyenne", Value = avg.ToString("0.0") + " / 5", Icon = "bi-star-half" },
                    new() { Label = "Avis signalés", Value = (await _context.Reviews.CountAsync(r => r.IsReported)).ToString(), Icon = "bi-flag", Css = "danger" },
                    new() { Label = "Messages échangés", Value = (await _context.Messages.CountAsync()).ToString(), Icon = "bi-chat-dots" },
                };

                // Combien d'avis ont 1 étoile, 2 étoiles, ... 5 étoiles
                var dist = await visible.GroupBy(r => r.Rating)
                                        .Select(g => new { Rating = g.Key, Count = g.Count() })
                                        .ToListAsync();
                foreach (var d in dist)
                    if (d.Rating >= 1 && d.Rating <= 5) vm.RatingDistribution[d.Rating - 1] = d.Count;

                vm.LatestReviews = await _context.Reviews
                    .Include(r => r.Author).Include(r => r.Property)
                    .OrderByDescending(r => r.CreatedAt).Take(5).ToListAsync();
            }
            else if (User.IsInRole("Owner"))
            {
                vm.Role = "Owner";

                int conversations = await _context.Messages
                    .Where(m => m.ReceiverId == me)
                    .Select(m => m.SenderId).Distinct().CountAsync();

                vm.Stats = new List<StatItem>
                {
                    new() { Label = "Messages non lus", Value = unreadMessages.ToString(), Icon = "bi-envelope", Css = unreadMessages > 0 ? "warn" : "" },
                    new() { Label = "Locataires en contact", Value = conversations.ToString(), Icon = "bi-people" },
                    new() { Label = "Notifications non lues", Value = unreadNotifs.ToString(), Icon = "bi-bell" },
                };

                // À ACTIVER À L'INTÉGRATION, quand la Personne 2 aura ajouté OwnerId dans Property :
                // var myIds = _context.Properties.Where(p => p.OwnerId == me).Select(p => p.Id);
                // vm.Stats.Add(new() { Label = "Mes logements", Value = (await myIds.CountAsync()).ToString(), Icon = "bi-house-door" });
                // var myReviews = _context.Reviews.Where(r => myIds.Contains(r.PropertyId) && !r.IsHidden);
                // vm.Stats.Add(new() { Label = "Avis reçus", Value = (await myReviews.CountAsync()).ToString(), Icon = "bi-star" });
                // vm.LatestReviews = await myReviews.Include(r => r.Author).Include(r => r.Property)
                //                        .OrderByDescending(r => r.CreatedAt).Take(5).ToListAsync();
            }
            else
            {
                vm.Role = "Tenant";

                vm.Stats = new List<StatItem>
                {
                    new() { Label = "Messages non lus", Value = unreadMessages.ToString(), Icon = "bi-envelope", Css = unreadMessages > 0 ? "warn" : "" },
                    new() { Label = "Mes avis", Value = (await _context.Reviews.CountAsync(r => r.AuthorId == me)).ToString(), Icon = "bi-star" },
                    new() { Label = "Notifications non lues", Value = unreadNotifs.ToString(), Icon = "bi-bell" },
                };

                vm.LatestReviews = await _context.Reviews
                    .Include(r => r.Property)
                    .Where(r => r.AuthorId == me)
                    .OrderByDescending(r => r.CreatedAt).Take(5).ToListAsync();
            }

            vm.LatestNotifications = await _context.Notifications
                .Where(n => n.UserId == me)
                .OrderByDescending(n => n.CreatedAt).Take(5).ToListAsync();

            return View(vm);
        }
    }
}
