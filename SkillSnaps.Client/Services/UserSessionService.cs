namespace SkillSnaps.Client.Services
{
    public class UserSessionService
    {
        public string? UserId { get; set; }
        public string? Role { get; set; }
        public int? PortfolioUserId { get; set; }

        // Optional: Track current editing state
        public int? CurrentProjectId { get; set; }
        public string? CurrentProjectTitle { get; set; }

        public void ClearSession()
        {
            UserId = null;
            Role = null;
            PortfolioUserId = null;
            CurrentProjectId = null;
            CurrentProjectTitle = null;
        }
    }
}
