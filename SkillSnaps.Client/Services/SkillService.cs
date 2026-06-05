using System.Net.Http.Json;
using SkillSnaps.Shared.Models; // Adjust if your models are in a different namespace


namespace SkillSnaps.Client.Services
{
    /// <summary>
    /// Service for performing CRUD operations on Skill entities via HTTP API.
    /// </summary>
    public class SkillService
    {
        private readonly HttpClient _http;

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillService"/> class.
        /// </summary>
        /// <param name="http">Injected HttpClient for API calls.</param>
        public SkillService(HttpClient http)
        {
            _http = http;
        }

        /// <summary>
        /// Fetches all skills from the API.
        /// </summary>
        /// <returns>List of Skill objects.</returns>
        public async Task<List<Skill>> GetSkillsAsync()
        {
            var skills = await _http.GetFromJsonAsync<List<Skill>>("api/skills");
            return skills ?? new List<Skill>();
        }

        /// <summary>
        /// Adds a new skill via the API.
        /// </summary>
        /// <param name="newSkill">The skill to add.</param>
        public async Task AddSkillAsync(Skill newSkill)
        {
            await _http.PostAsJsonAsync("api/skills", newSkill);
        }

        /// <summary>
        /// Updates an existing skill via the API.
        /// </summary>
        /// <param name="skill">The skill to update.</param>
        public async Task UpdateSkillAsync(Skill skill)
        {
            await _http.PutAsJsonAsync($"api/skills/{skill.Id}", skill);
        }

        /// <summary>
        /// Deletes a skill by ID via the API.
        /// </summary>
        /// <param name="id">The ID of the skill to delete.</param>
        public async Task DeleteSkillAsync(int id)
        {
            await _http.DeleteAsync($"api/skills/{id}");
        }
    }
}
