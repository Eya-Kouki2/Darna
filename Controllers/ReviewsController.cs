using Darna.Data;                          // pour ApplicationDbContext
using Darna.Models;                        // pour Review, ApplicationUser...
using Darna.Services;                      // pour INotificationService
using Microsoft.AspNetCore.Authorization;  // pour [Authorize]
using Microsoft.AspNetCore.Identity;       // pour UserManager
using Microsoft.AspNetCore.Mvc;            // pour Controller, IActionResult
using Microsoft.EntityFrameworkCore;       // pour Include, ToListAsync, AnyAsync...

namespace Darna.Controllers
{
    // ": Controller" = c'est un contrôleur MVC → URL /Reviews/...
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;             // la base de données
        private readonly UserManager<ApplicationUser> _userManager; // qui est connecté ?
        private readonly INotificationService _notif;               // mon service

        // Injection de dépendances : ASP.NET fournit les 3 objets automatiquement
        public ReviewsController(ApplicationDbContext context,
                                 UserManager<ApplicationUser> userManager,
                                 INotificationService notif)
        {
            _context = context;
            _userManager = userManager;
            _notif = notif;
        }

        // URL : /Reviews → liste des logements avec leur note moyenne
        public async Task<IActionResult> Index()
        {
            var properties = await _context.Properties.ToListAsync();   // tous les logements

            // Calcul par logement : note moyenne + nombre d'avis (sans les masqués)
            var stats = await _context.Reviews
                .Where(r => !r.IsHidden)                // filtre : avis visibles seulement
                .GroupBy(r => r.PropertyId)             // regroupe les avis par logement
                .Select(g => new                        // pour chaque groupe :
                {
                    PropertyId = g.Key,                 //   le n° du logement
                    Avg = g.Average(r => r.Rating),     //   la moyenne des notes
                    Count = g.Count()                   //   le nombre d'avis
                })
                .ToListAsync();                         // exécute la requête SQL

            // Transforme la liste en dictionnaire : n° du logement → (moyenne, nombre)
            ViewBag.Stats = stats.ToDictionary(s => s.PropertyId, s => (s.Avg, s.Count));
            return View(properties);                    // affiche Views/Reviews/Index.cshtml
        }

        // URL : /Reviews/Details/5 → les avis du logement n°5
        public async Task<IActionResult> Details(int id)
        {
            var property = await _context.Properties.FindAsync(id);  // cherche par clé primaire
            if (property == null) return NotFound();                // n'existe pas → erreur 404

            var reviews = await _context.Reviews
                .Include(r => r.Author)                    // charge AUSSI l'auteur (sinon Author = null)
                .Where(r => r.PropertyId == id && !r.IsHidden)  // de ce logement + visibles
                .OrderByDescending(r => r.CreatedAt)       // du plus récent au plus ancien
                .ToListAsync();

            ViewBag.Property = property;
            ViewBag.Average = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0;
            //                ↑ condition ? valeur si vrai : valeur si faux (évite de diviser par 0)

            var userId = _userManager.GetUserId(User);     // Id de l'utilisateur connecté (null si invité)
            ViewBag.AlreadyReviewed = userId != null &&
                await _context.Reviews.AnyAsync(r => r.PropertyId == id && r.AuthorId == userId);
            //  ↑ AnyAsync = "existe-t-il au moins un..." → true / false (cache le formulaire si déjà noté)

            return View(reviews);
        }

        [HttpPost]                       // appelée par un FORMULAIRE (pas un simple lien)
        [Authorize(Roles = "Tenant")]    // seulement un locataire connecté
        public async Task<IActionResult> Create(int propertyId, int rating, string comment)
        //                                       ↑ valeurs remplies automatiquement depuis les champs
        //                                         du formulaire (name="rating"...) = "model binding"
        {
            var userId = _userManager.GetUserId(User)!;   // ! = "je sais que ce n'est pas null"

            // 1) Validation des données
            if (rating < 1 || rating > 5 || string.IsNullOrWhiteSpace(comment))
            {
                TempData["Error"] = "Choisissez une note de 1 à 5 et écrivez un commentaire.";  // message gardé après redirection
                return RedirectToAction("Details", new { id = propertyId });
            }

            // 2) Le logement existe-t-il ?
            if (!await _context.Properties.AnyAsync(p => p.Id == propertyId))
                return NotFound();

            // 3) Règle métier : un seul avis par locataire et par logement
            if (await _context.Reviews.AnyAsync(r => r.PropertyId == propertyId && r.AuthorId == userId))
            {
                TempData["Error"] = "Vous avez déjà donné votre avis sur ce logement.";
                return RedirectToAction("Details", new { id = propertyId });
            }

            // 4) Enregistrement
            _context.Reviews.Add(new Review
            {
                PropertyId = propertyId,
                AuthorId = userId,
                Rating = rating,
                Comment = comment.Trim()                   // Trim = enlève les espaces au début/fin
            });
            await _context.SaveChangesAsync();             // INSERT dans la base

            TempData["Success"] = "Merci ! Votre avis a été publié.";
            return RedirectToAction("Details", new { id = propertyId });   // retour à la page
        }

        [HttpPost]
        [Authorize]                      // n'importe quel utilisateur CONNECTÉ
        public async Task<IActionResult> ReportReview(int id, string? reason)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return NotFound();

            review.IsReported = true;                      // on MODIFIE l'objet...
            review.ReportReason = string.IsNullOrWhiteSpace(reason) ? "Contenu inapproprié" : reason.Trim();
            await _context.SaveChangesAsync();             // ...et EF fait un UPDATE automatiquement

            await _notif.NotifyRoleAsync("Admin", "Un avis a été signalé et attend la modération.", "/Reviews/Moderation");
            //     ↑ MON SERVICE : prévient tous les admins
            TempData["Success"] = "Avis signalé. Un administrateur va le vérifier.";
            return RedirectToAction("Details", new { id = review.PropertyId });
        }

        [Authorize(Roles = "Admin")]                       // page réservée à l'admin
        public async Task<IActionResult> Moderation()      // URL : /Reviews/Moderation
        {
            var reported = await _context.Reviews
                .Include(r => r.Author)                    // charge l'auteur
                .Include(r => r.Property)                  // ET le logement
                .Where(r => r.IsReported)                  // seulement les signalés
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(reported);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Keep(int id)      // l'avis est correct → on le garde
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

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Hide(int id)      // l'avis n'est pas correct → on le masque
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                review.IsHidden = true;
                review.IsReported = false;
                await _context.SaveChangesAsync();
                await _notif.NotifyAsync(review.AuthorId, "Un de vos avis a été masqué par la modération.");
                //     ↑ MON SERVICE : prévient l'auteur
            }
            return RedirectToAction("Moderation");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)    // suppression définitive
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null)
            {
                _context.Reviews.Remove(review);           // DELETE
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Moderation");
        }
    }
}