using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLittleRPG.Migrations
{
    /// <inheritdoc />
    public partial class AjoutTuilesDecouvertes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TuilesDecouvertes",
                columns: table => new
                {
                    IdPersonnage = table.Column<int>(type: "int", nullable: false),
                    PositionX = table.Column<int>(type: "int", nullable: false),
                    PositionY = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TuilesDecouvertes", x => new { x.IdPersonnage, x.PositionX, x.PositionY });
                    table.ForeignKey(
                        name: "FK_TuilesDecouvertes_Personnages_IdPersonnage",
                        column: x => x.IdPersonnage,
                        principalTable: "Personnages",
                        principalColumn: "IdPersonnage",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TuilesDecouvertes_Tile_PositionX_PositionY",
                        columns: x => new { x.PositionX, x.PositionY },
                        principalTable: "Tile",
                        principalColumns: new[] { "PositionX", "PositionY" },
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_TuilesDecouvertes_PositionX_PositionY",
                table: "TuilesDecouvertes",
                columns: new[] { "PositionX", "PositionY" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TuilesDecouvertes");
        }
    }
}
