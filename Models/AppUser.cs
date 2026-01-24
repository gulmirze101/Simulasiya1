using Microsoft.AspNetCore.Identity;

namespace Simulation_1.Models
{
    public class AppUser: IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
