
using Microsoft.AspNetCore.Identity;

namespace ProfitGuard.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string BusinessName { get; set; } = string.Empty;

        public string OwnerName { get; set; } = string.Empty;
    }
}
