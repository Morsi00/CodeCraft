using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeCraft.Migrations
{
    /// <inheritdoc />
    public partial class v21 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProjectRequests_Industries_IndustryId",
                table: "ProjectRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ProjectRequests_Services_ServiceId",
                table: "ProjectRequests");

            migrationBuilder.DropIndex(
                name: "IX_ProjectRequests_IndustryId",
                table: "ProjectRequests");

            migrationBuilder.DropIndex(
                name: "IX_ProjectRequests_ServiceId",
                table: "ProjectRequests");

            migrationBuilder.DropColumn(
                name: "IndustryId",
                table: "ProjectRequests");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "ProjectRequests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IndustryId",
                table: "ProjectRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServiceId",
                table: "ProjectRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectRequests_IndustryId",
                table: "ProjectRequests",
                column: "IndustryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectRequests_ServiceId",
                table: "ProjectRequests",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectRequests_Industries_IndustryId",
                table: "ProjectRequests",
                column: "IndustryId",
                principalTable: "Industries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProjectRequests_Services_ServiceId",
                table: "ProjectRequests",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id");
        }
    }
}
