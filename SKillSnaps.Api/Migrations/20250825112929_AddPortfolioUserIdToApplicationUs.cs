using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillSnaps.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddPortfolioUserIdToApplicationUs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PortfolioUserId",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PortfolioUserId",
                table: "AspNetUsers");
        }
    }
}
