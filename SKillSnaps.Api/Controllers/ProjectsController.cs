using Microsoft.AspNetCore.Mvc;
using SkillSnaps.Api.Data;
using SkillSnaps.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace SkillSnaps.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly SkillSnapsContext _context;
        private readonly IMemoryCache _cache;

        public ProjectsController(SkillSnapsContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        /// <summary>
        /// Get projects with optional pagination and search.
        /// GET /api/projects?page=1&pageSize=10&search=blazor
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetProjects(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            var stopwatch = Stopwatch.StartNew();

            var query = _context.Projects.AsNoTracking().AsQueryable();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(searchLower) ||
                    p.Description.ToLower().Contains(searchLower));
            }

            var totalCount = await query.CountAsync();

            var projects = await query
                .OrderByDescending(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            stopwatch.Stop();
            Console.WriteLine($"[ProjectsController] Duration: {stopwatch.ElapsedMilliseconds} ms | Page: {page} | Total: {totalCount}");

            return Ok(new PagedResult<Project>
            {
                Items = projects,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Project>> AddProject([FromBody] Project project)
        {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("[AddProject] Invalid model state.");
                return BadRequest(ModelState);
            }

            if (project.PortfolioUserId <= 0)
            {
                Console.WriteLine("[AddProject] Missing or invalid PortfolioUserId.");
                return BadRequest("PortfolioUserId is required.");
            }

            Console.WriteLine($"[AddProject] Incoming project for PortfolioUserId: {project.PortfolioUserId}");

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            _cache.Remove("projects"); // Invalidate cache

            return CreatedAtAction(nameof(GetProjects), new { id = project.Id }, project);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProject(int id, Project project)
        {
            var existingProject = await _context.Projects
                .Include(p => p.PortfolioUser)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existingProject == null)
                return NotFound();

            existingProject.Title = project.Title;
            existingProject.Description = project.Description;
            existingProject.ImageUrl = project.ImageUrl;

            await _context.SaveChangesAsync();
            _cache.Remove("projects"); // Invalidate cache

            return Ok(existingProject);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
                return NotFound();

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();

            _cache.Remove("projects"); // Invalidate cache

            return NoContent();
        }
    }
}
