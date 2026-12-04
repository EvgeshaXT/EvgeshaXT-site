using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvgeshaXT.Migrations
{
    /// <inheritdoc />
    public partial class RenameNameToNicknameAndAddAlternateKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Users",
                newName: "Nickname");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Users_Nickname",
                table: "Users",
                column: "Nickname");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_Users_Nickname",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "Nickname",
                table: "Users",
                newName: "Name");
        }
    }
}
