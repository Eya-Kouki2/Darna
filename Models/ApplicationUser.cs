using Microsoft.AspNetCore.Identity;

namespace Darna.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = "";
        public bool IsSuspended { get; set; } = false;   // compte suspendu ?
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
