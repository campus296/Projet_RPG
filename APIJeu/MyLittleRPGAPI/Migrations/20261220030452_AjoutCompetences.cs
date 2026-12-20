using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyLittleRPG.Migrations
{
    /// <inheritdoc />
    public partial class AjoutCompetences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Competences",
                columns: table => new
                {
                    IdCompetence = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nom = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CoutMana = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Competences", x => x.IdCompetence);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CompetencePersonnage",
                columns: table => new
                {
                    CompetencesIdCompetence = table.Column<int>(type: "int", nullable: false),
                    PersonnagesIdPersonnage = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetencePersonnage", x => new { x.CompetencesIdCompetence, x.PersonnagesIdPersonnage });
                    table.ForeignKey(
                        name: "FK_CompetencePersonnage_Competences_CompetencesIdCompetence",
                        column: x => x.CompetencesIdCompetence,
                        principalTable: "Competences",
                        principalColumn: "IdCompetence",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompetencePersonnage_Personnages_PersonnagesIdPersonnage",
                        column: x => x.PersonnagesIdPersonnage,
                        principalTable: "Personnages",
                        principalColumn: "IdPersonnage",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CompetencePersonnage_PersonnagesIdPersonnage",
                table: "CompetencePersonnage",
                column: "PersonnagesIdPersonnage");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompetencePersonnage");

            migrationBuilder.DropTable(
                name: "Competences");
        }
    }
}
