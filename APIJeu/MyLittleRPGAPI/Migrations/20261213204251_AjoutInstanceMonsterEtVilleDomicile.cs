using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLittleRPG.Migrations
{
    /// <inheritdoc />
    public partial class AjoutInstanceMonsterEtVilleDomicile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VilleDomicileX",
                table: "Personnages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VilleDomicileY",
                table: "Personnages",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "InstanceMonsters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    MonsterId = table.Column<int>(type: "int", nullable: false),
                    PositionX = table.Column<int>(type: "int", nullable: false),
                    PositionY = table.Column<int>(type: "int", nullable: false),
                    Niveau = table.Column<int>(type: "int", nullable: false),
                    PV = table.Column<int>(type: "int", nullable: false),
                    PVMax = table.Column<int>(type: "int", nullable: false),
                    Force = table.Column<int>(type: "int", nullable: false),
                    Defense = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstanceMonsters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstanceMonsters_Monster_MonsterId",
                        column: x => x.MonsterId,
                        principalTable: "Monster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InstanceMonsters_Tile_PositionX_PositionY",
                        columns: x => new { x.PositionX, x.PositionY },
                        principalTable: "Tile",
                        principalColumns: new[] { "PositionX", "PositionY" },
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Personnages_VilleDomicileX_VilleDomicileY",
                table: "Personnages",
                columns: new[] { "VilleDomicileX", "VilleDomicileY" });

            migrationBuilder.CreateIndex(
                name: "IX_InstanceMonsters_MonsterId",
                table: "InstanceMonsters",
                column: "MonsterId");

            migrationBuilder.CreateIndex(
                name: "IX_InstanceMonsters_PositionX_PositionY",
                table: "InstanceMonsters",
                columns: new[] { "PositionX", "PositionY" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Personnages_Tile_VilleDomicileX_VilleDomicileY",
                table: "Personnages",
                columns: new[] { "VilleDomicileX", "VilleDomicileY" },
                principalTable: "Tile",
                principalColumns: new[] { "PositionX", "PositionY" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personnages_Tile_VilleDomicileX_VilleDomicileY",
                table: "Personnages");

            migrationBuilder.DropTable(
                name: "InstanceMonsters");

            migrationBuilder.DropIndex(
                name: "IX_Personnages_VilleDomicileX_VilleDomicileY",
                table: "Personnages");

            migrationBuilder.DropColumn(
                name: "VilleDomicileX",
                table: "Personnages");

            migrationBuilder.DropColumn(
                name: "VilleDomicileY",
                table: "Personnages");
        }
    }
}
