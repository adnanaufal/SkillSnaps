using System.Net.Http.Json;
using SkillSnaps.Shared.Models;

namespace SkillSnaps.Client.Services
{
    public class PortfolioUserService
    {
        private readonly HttpClient _http;
        public PortfolioUserService(HttpClient http)
        {
            _http = http;
        }

        public async Task<PortfolioUser?> GetPortfolioUserByIdentityUserIdAsync(string identityUserId)
        {
            return await _http.GetFromJsonAsync<PortfolioUser>($"api/portfoliousers/identity/{identityUserId}");
        }
    }
}
