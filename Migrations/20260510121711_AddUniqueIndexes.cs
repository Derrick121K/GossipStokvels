using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GossipStokvels.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StokvelMembers_StokvelId",
                table: "StokvelMembers");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PhoneNumber",
                table: "Users",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StokvelMembers_StokvelId_UserId",
                table: "StokvelMembers",
                columns: new[] { "StokvelId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OtpCodes_PhoneNumber_ExpiresAt",
                table: "OtpCodes",
                columns: new[] { "PhoneNumber", "ExpiresAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_PhoneNumber",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_StokvelMembers_StokvelId_UserId",
                table: "StokvelMembers");

            migrationBuilder.DropIndex(
                name: "IX_OtpCodes_PhoneNumber_ExpiresAt",
                table: "OtpCodes");

            migrationBuilder.CreateIndex(
                name: "IX_StokvelMembers_StokvelId",
                table: "StokvelMembers",
                column: "StokvelId");
        }
    }
}
