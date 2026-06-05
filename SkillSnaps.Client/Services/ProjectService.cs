using System.Net.Http.Json;
using SkillSnaps.Shared.Models;

namespace SkillSnaps.Client.Services
{
    /// <summary>
    /// Service for performing CRUD operations on Project entities via HTTP API.
    /// </summary>
    public class ProjectService
    {
        private readonly HttpClient _http;

        public ProjectService(HttpClient http)
        {
            _http = http;
        }

        /// <summary>
        /// Fetches projects from the API with optional pagination and search.
        /// </summary>
        public async Task<PagedResult<Project>?> GetProjectsAsync(int page = 1, int pageSize = 10, string? search = null)
        {
            try
            {
                var query = $"api/projects?page={page}&pageSize={pageSize}";
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query += $"&search={Uri.EscapeDataString(search)}";
                }

                return await _http.GetFromJsonAsync<PagedResult<Project>>(query);
            }
            catch (HttpRequestException ex)
            {
                Console.Error.WriteLine($"Request error while fetching projects: {ex.Message}");
                return null;
            }
        }

        public async Task AddProjectAsync(Project newProject)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/projects", newProject);
                if (!response.IsSuccessStatusCode)
                {
                    Console.Error.WriteLine($"Failed to add project: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.Error.WriteLine($"Request error while adding project: {ex.Message}");
            }
        }

        public async Task UpdateProjectAsync(Project project)
        {
            await _http.PutAsJsonAsync($"api/projects/{project.Id}", project);
        }

        public async Task DeleteProjectAsync(int id)
        {
            await _http.DeleteAsync($"api/projects/{id}");
        }
    }
}
