using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillSnaps.Api.Migrations
{
    /// <inheritdoc />
    public partial class SecondCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "PortfolioUsers");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "PortfolioUsers");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "PortfolioUsers",
                newName: "IdentityUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IdentityUserId",
                table: "PortfolioUsers",
                newName: "Role");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "PortfolioUsers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "PortfolioUsers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
