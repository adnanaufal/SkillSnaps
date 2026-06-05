using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillSnaps.Shared.Models

{
    public class Skill
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Level is required")]
        public string Level { get; set; } = "";

        // Foreign Key
        [ForeignKey("PortfolioUser")]
        public int PortfolioUserId { get; set; }

        // Navigation
        public PortfolioUser PortfolioUser { get; set; } = null!;
    }
}
