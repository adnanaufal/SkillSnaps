using Microsoft.EntityFrameworkCore;
using SkillSnaps.Shared.Models;
using SkillSnaps.Api.Auth;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace SkillSnaps.Api.Data

{
    public partial class SkillSnapsContext : IdentityDbContext<ApplicationUser>
    {
        public SkillSnapsContext(DbContextOptions<SkillSnapsContext> options) : base(options) { }

        public DbSet<PortfolioUser> PortfolioUsers { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Skill> Skills { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Optional: configure relationships or seed data
        }
    }
}
