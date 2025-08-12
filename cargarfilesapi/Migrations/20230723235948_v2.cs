using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cargarfilesapi.Migrations
{
    /// <inheritdoc />
    public partial class v2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Roles_Idrol",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_Idrol",
                table: "Users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Users_Idrol",
                table: "Users",
                column: "Idrol");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Roles_Idrol",
                table: "Users",
                column: "Idrol",
                principalTable: "Roles",
                principalColumn: "IdRol");
        }
    }
}
