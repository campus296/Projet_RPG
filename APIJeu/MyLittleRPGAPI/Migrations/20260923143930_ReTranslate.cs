using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLittleRPG.Migrations
{
    /// <inheritdoc />
    public partial class ReTranslate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TileType",
                table: "Tile",
                newName: "TypeTuile");

            migrationBuilder.RenameColumn(
                name: "Crossable",
                table: "Tile",
                newName: "EstTraversable");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TypeTuile",
                table: "Tile",
                newName: "TileType");

            migrationBuilder.RenameColumn(
                name: "EstTraversable",
                table: "Tile",
                newName: "Crossable");
        }
    }
}
