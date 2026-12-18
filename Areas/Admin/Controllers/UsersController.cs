using System.Security.Claims;
using Darna.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Darna.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // L'admin ne doit pas se suspendre ni changer son propre rôle
        private bool IsCurrentUser(string id) =>
            id == User.FindFirstValue(ClaimTypes.NameIdentifier);

        private IActionResult RefuseSelf()
        {
            TempData["Error"] = "Vous ne pouvez pas modifier votre propre compte.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();

            // On prépare un dictionnaire : id utilisateur -> rôle
            var roles = new Dictionary<string, string>();
            foreach (var u in users)
                roles[u.Id] = await _userService.GetRoleAsync(u);

            ViewBag.Roles = roles;
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> Suspend(string id)
        {
            if (IsCurrentUser(id)) return RefuseSelf();

            await _userService.SuspendAsync(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Activate(string id)
        {
            await _userService.ActivateAsync(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string id, string role)
        {
            if (IsCurrentUser(id)) return RefuseSelf();

            await _userService.ChangeRoleAsync(id, role);
            return RedirectToAction("Index");
        }
    }
}
