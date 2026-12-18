using Darna.Data;
using Darna.Models;
using Darna.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Darna.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notif;

        public ReviewsController(ApplicationDbContext context,
                                 UserManager<ApplicationUser> userManager,
                                 INotificationService notif)
        {
            _context = context;
            _userManager = userManager;
            _notif = notif;
        }

        // ---------- LISTE DES LOGEMENTS AVEC LEUR NOTE MOYENNE ----------
        // /Reviews
        public async Task<IActionResult> Index()
        {
            var properties = await _context.Properties.ToListAsync();

            // Note moyenne et nombre d'avis visibles par logement
            var stats = await _context.Reviews
                .Where(r => !r.IsHidden)
                .GroupBy(r => r.PropertyId)
                .Select(g => new { PropertyId = g.Key, Avg = g.Average(r => r.Rating), Count = g.Count() })
                .ToListAsync();

            ViewBag.Stats = stats.ToDictionary(s => s.PropertyId, s => (s.Avg, s.Count));
            return View(properties);
        }

        // ---------- AVIS D'UN LOGEMENT ----------
        // /Reviews/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();

            var reviews = await _context.Reviews
                .Include(r => r.Author)
                .Where(r => r.PropertyId == id && !r.IsHidden)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewBag.Property = property;
            ViewBag.Average = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0;

            // Le locataire connecté a-t-il déjà donné son avis ?
            var userId = _userManager.GetUserId(User);
            ViewBag.AlreadyReviewed = userId != null &&
                await _context.Reviews.AnyAsync(r => r.PropertyId == id && r.AuthorId == userId);

            return View(reviews);
        }

        // ---------- AJOUTER UN AVIS (locataire) ----------
        [HttpPost]
        [Authorize(Roles = "Tenant")]
        public async Task<IActionResult> Create(int propertyId, int rating, string comment)
        {
            var userId = _userManager.GetUserId(User)!;

            if (rating < 1 || rating > 5 || string.IsNullOrWhiteSpace(comment))
            {
                TempData["Error"] = "Choisissez une note de 1 à 5 et écrivez un commentaire.";
                return RedirectToAction("Details", new { id = propertyId });
            }

            if (!await _context.Properties.AnyAsync(p => p.Id == propertyId))
                return NotFound();

            // Un seul avis par locataire et par logement
            if (await _context.Reviews.AnyAsync(r => r.PropertyId == propertyId && r.AuthorId == userId))
            {
                TempData["Error"] = "Vous avez déjà donné votre avis sur ce logement.";
                return RedirectToAction("Details", new { id = propertyId });
            }

            _context.Reviews.Add(new Review
            {
                PropertyId = propertyId,
                AuthorId = userId,
                Rating = rating,
                Comment = comment.Trim()
            });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Merci ! Votre avis a été publié.";
            return RedirectToAction("Details", new { id = propertyId });
        }

        // ---------- SIGNALER UN AVIS (tout utilisateur connecté) ----------
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ReportReview(int id, string? reason)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();

            review.IsReported = true;
            review.ReportReason = string.IsNullOrWhiteSpace(reason) ? "Contenu inapproprié" : reason.Trim();
            await _context.SaveChangesAsync();

            // Prévenir les administrateurs
            await _notif.NotifyRoleAsync("Admin", "Un avis a été signalé et attend la modération.", "/Reviews/Moderation");

            TempData["Success"] = "Avis signalé. Un administrateur va le vérifier.";
            return RedirectToAction("Details", new { id = review.PropertyId });
        }

        // ---------- MODÉRATION (admin) ----------
        // /Reviews/Moderation
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Moderation()
        {
            var reported = await _context.Reviews
                .Include(r => r.Author)
                .Include(r => r.Property)
                .Where(r => r.IsReported)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(reported);
        }

        // L'avis est correct : on retire le signalement
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Keep(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                review.IsReported = false;
                review.ReportReason = null;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Moderation");
        }

        // L'avis n'est pas correct : on le masque et on prévient l'auteur
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Hide(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                review.IsHidden = true;
                review.IsReported = false;
                await _context.SaveChangesAsync();
                await _notif.NotifyAsync(review.AuthorId, "Un de vos avis a été masqué par la modération.");
            }
            return RedirectToAction("Moderation");
        }

        // Suppression définitive
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Moderation");
        }
    }
}
