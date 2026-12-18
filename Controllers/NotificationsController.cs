using Darna.Data;
using Darna.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Darna.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ---------- MES NOTIFICATIONS ----------
        // /Notifications
        public async Task<IActionResult> Index()
        {
            var me = _userManager.GetUserId(User)!;
            var list = await _context.Notifications
                .Where(n => n.UserId == me)
                .OrderByDescending(n => n.CreatedAt)
                .Take(50)
                .ToListAsync();
            return View(list);
        }

        // ---------- OUVRIR UNE NOTIFICATION ----------
        // La marque comme lue, puis va vers la page liée
        public async Task<IActionResult> Open(int id)
        {
            var me = _userManager.GetUserId(User)!;
            var n = await _context.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == me);
            if (n == null) return NotFound();

            n.IsRead = true;
            await _context.SaveChangesAsync();

            // Url.IsLocalUrl : on n'ouvre que des liens internes au site (sécurité)
            if (!string.IsNullOrEmpty(n.Link) && Url.IsLocalUrl(n.Link))
                return Redirect(n.Link);

            return RedirectToAction("Index");
        }

        // ---------- TOUT MARQUER COMME LU ----------
        [HttpPost]
        public async Task<IActionResult> MarkAllRead()
        {
            var me = _userManager.GetUserId(User)!;
            var unread = await _context.Notifications.Where(n => n.UserId == me && !n.IsRead).ToListAsync();
            foreach (var n in unread) n.IsRead = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // ---------- SUPPRIMER UNE NOTIFICATION ----------
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var me = _userManager.GetUserId(User)!;
            var n = await _context.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == me);
            if (n != null)
            {
                _context.Notifications.Remove(n);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
