using Microsoft.AspNetCore.Identity;

namespace SkillSnaps.Api.Auth
{
    public class ApplicationUser : IdentityUser
    {
        // Link to PortfolioUser
        public int? PortfolioUserId { get; set; }
    }
}
