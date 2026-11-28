using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeCraft.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamMemberDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "TeamMembers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryTech",
                table: "TeamMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoleBadge",
                table: "TeamMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Seniority",
                table: "TeamMembers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specialty",
                table: "TeamMembers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "TeamMembers");

            migrationBuilder.DropColumn(
                name: "PrimaryTech",
                table: "TeamMembers");

            migrationBuilder.DropColumn(
                name: "RoleBadge",
                table: "TeamMembers");

            migrationBuilder.DropColumn(
                name: "Seniority",
                table: "TeamMembers");

            migrationBuilder.DropColumn(
                name: "Specialty",
                table: "TeamMembers");
        }
    }
}
