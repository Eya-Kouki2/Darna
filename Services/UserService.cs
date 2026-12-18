using Darna.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Darna.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<ApplicationUser>> GetAllUsersAsync()
        {
            return await _userManager.Users.ToListAsync();
        }

        public async Task<string> GetRoleAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            return roles.FirstOrDefault() ?? "Aucun";
        }

        public async Task SuspendAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsSuspended = true;
                // Déconnecte les sessions déjà ouvertes
                await _userManager.UpdateSecurityStampAsync(user);
            }
        }

        public async Task ActivateAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsSuspended = false;
                await _userManager.UpdateAsync(user);
            }
        }

        public async Task ChangeRoleAsync(string userId, string newRole)
        {
            string[] allowed = { "Admin", "Owner", "Tenant" };
            if (!allowed.Contains(newRole)) return;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return;

            var oldRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, oldRoles);
            await _userManager.AddToRoleAsync(user, newRole);
            await _userManager.UpdateSecurityStampAsync(user);
        }
    }
}
