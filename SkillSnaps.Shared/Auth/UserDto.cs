namespace SkillSnaps.Shared.Auth;

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public int? PortfolioUserId { get; set; }
    public List<string> Roles { get; set; } = new();
}
