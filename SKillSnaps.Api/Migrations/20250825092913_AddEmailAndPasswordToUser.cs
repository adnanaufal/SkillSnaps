using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillSnaps.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailAndPasswordToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "PortfolioUsers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "PortfolioUsers");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "PortfolioUsers");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "PortfolioUsers");
        }
    }
}
