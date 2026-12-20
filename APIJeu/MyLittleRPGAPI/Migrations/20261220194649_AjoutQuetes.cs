using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLittleRPG.Migrations
{
    /// <inheritdoc />
    public partial class AjoutQuetes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Quetes",
                columns: table => new
                {
                    IdQuete = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nom = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ExperienceRecompense = table.Column<int>(type: "int", nullable: false),
                    NiveauMinimum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quetes", x => x.IdQuete);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PersonnageQuete",
                columns: table => new
                {
                    PersonnagesIdPersonnage = table.Column<int>(type: "int", nullable: false),
                    QuetesIdQuete = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonnageQuete", x => new { x.PersonnagesIdPersonnage, x.QuetesIdQuete });
                    table.ForeignKey(
                        name: "FK_PersonnageQuete_Personnages_PersonnagesIdPersonnage",
                        column: x => x.PersonnagesIdPersonnage,
                        principalTable: "Personnages",
                        principalColumn: "IdPersonnage",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonnageQuete_Quetes_QuetesIdQuete",
                        column: x => x.QuetesIdQuete,
                        principalTable: "Quetes",
                        principalColumn: "IdQuete",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_PersonnageQuete_QuetesIdQuete",
                table: "PersonnageQuete",
                column: "QuetesIdQuete");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonnageQuete");

            migrationBuilder.DropTable(
                name: "Quetes");
        }
    }
}
