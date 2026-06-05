using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillSnaps.Shared.Models

{
    public class Project
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        public string Title { get; set; }= ""; 

        public string Description { get; set; } = ""; 

        public string ImageUrl { get; set; } = "";

        // Foreign Key
        [ForeignKey("PortfolioUser")]
        public int PortfolioUserId { get; set; }

        // Navigation
        public PortfolioUser? PortfolioUser { get; set; }
    }
}
