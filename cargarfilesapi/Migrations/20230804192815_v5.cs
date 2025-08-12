using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cargarfilesapi.Migrations
{
    /// <inheritdoc />
    public partial class v5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Images_Products_IdProducto",
                table: "Images");

            migrationBuilder.DropIndex(
                name: "IX_Images_IdProducto",
                table: "Images");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Images_IdProducto",
                table: "Images",
                column: "IdProducto");

            migrationBuilder.AddForeignKey(
                name: "FK_Images_Products_IdProducto",
                table: "Images",
                column: "IdProducto",
                principalTable: "Products",
                principalColumn: "IdProducto",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
