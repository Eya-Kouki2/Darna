using Darna.Data;
using Darna.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Darna.Controllers
{
    // Connexion simplifiée : on choisit qui on est dans une liste
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Login()
        {
            ViewBag.Tenants = await _context.Tenants.OrderBy(t => t.FullName).ToListAsync();
            ViewBag.Owners = await _context.Owners.OrderBy(o => o.FullName).ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string role, int id)
        {
            // On vérifie dans la base que la personne existe vraiment
            if (role == CurrentUser.RoleAdmin)
            {
                SaveInSession(role, 0, "Administrateur");
            }
            else if (role == CurrentUser.RoleTenant)
            {
                var tenant = await _context.Tenants.FindAsync(id);

                if (tenant == null)
                {
                    return RedirectToAction(nameof(Login));
                }

                SaveInSession(role, tenant.Id, tenant.FullName);
            }
            else if (role == CurrentUser.RoleOwner)
            {
                var owner = await _context.Owners.FindAsync(id);

                if (owner == null)
                {
                    return RedirectToAction(nameof(Login));
                }

                SaveInSession(role, owner.Id, owner.FullName);
            }
            else
            {
                return RedirectToAction(nameof(Login));
            }

            return RedirectToAction("Index", "Properties");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Properties");
        }

        private void SaveInSession(string role, int id, string name)
        {
            HttpContext.Session.SetString("Role", role);
            HttpContext.Session.SetInt32("UserId", id);
            HttpContext.Session.SetString("UserName", name);
        }
    }
}
