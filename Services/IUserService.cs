using Darna.Models;

namespace Darna.Services
{
    public interface IUserService
    {
        Task<List<ApplicationUser>> GetAllUsersAsync();
        Task<string> GetRoleAsync(ApplicationUser user);
        Task SuspendAsync(string userId);
        Task ActivateAsync(string userId);
        Task ChangeRoleAsync(string userId, string newRole);
    }
}
