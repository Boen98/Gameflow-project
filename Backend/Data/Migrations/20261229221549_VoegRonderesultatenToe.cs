using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauarntMinimalApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class VoegRonderesultatenToe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ronderesultaten",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RondeVoortgangId = table.Column<int>(type: "int", nullable: false),
                    Omzet = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Kosten = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Winst = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    AantalKlanten = table.Column<int>(type: "int", nullable: false),
                    Klanttevredenheid = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Cash = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Bezetting = table.Column<decimal>(type: "decimal(18,12)", precision: 18, scale: 12, nullable: false),
                    Duurzaamheid = table.Column<decimal>(type: "decimal(7,4)", precision: 7, scale: 4, nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,12)", precision: 18, scale: 12, nullable: false),
                    BerekendOp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ronderesultaten", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ronderesultaten_teamRondeVoortgangen_RondeVoortgangId",
                        column: x => x.RondeVoortgangId,
                        principalTable: "teamRondeVoortgangen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ronderesultaten_RondeVoortgangId",
                table: "ronderesultaten",
                column: "RondeVoortgangId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ronderesultaten");
        }
    }
}
