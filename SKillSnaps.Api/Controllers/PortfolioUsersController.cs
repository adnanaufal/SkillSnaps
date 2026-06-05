using Microsoft.AspNetCore.Mvc;
using SkillSnaps.Api.Data;
using SkillSnaps.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace SkillSnaps.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioUsersController : ControllerBase
    {
        private readonly SkillSnapsContext _context;

        public PortfolioUsersController(SkillSnapsContext context)
        {
            _context = context;
        }

        // GET: api/portfoliousers/identity/{identityUserId}
        [HttpGet("identity/{identityUserId}")]
    public async Task<ActionResult<PortfolioUser>> GetByIdentityUserId(string identityUserId)
    {
        var user = await _context.PortfolioUsers
            .Include(p => p.Projects)
            .Include(p => p.Skills)
            .FirstOrDefaultAsync(p => p.IdentityUserId == identityUserId);

        if (user == null)
        {
            Console.WriteLine($"[PortfolioUsersController] No PortfolioUser found for IdentityUserId: {identityUserId}");
            return NotFound();
        }

        return Ok(user);
    }

    }
}
