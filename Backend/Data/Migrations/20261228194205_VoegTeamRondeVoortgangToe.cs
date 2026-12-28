using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauarntMinimalApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class VoegTeamRondeVoortgangToe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "teamRondeVoortgangen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    RondeId = table.Column<int>(type: "int", nullable: false),
                    IsAfgerond = table.Column<bool>(type: "bit", nullable: false),
                    AfgerondOp = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teamRondeVoortgangen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_teamRondeVoortgangen_rondes_RondeId",
                        column: x => x.RondeId,
                        principalTable: "rondes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_teamRondeVoortgangen_teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_teamRondeVoortgangen_RondeId",
                table: "teamRondeVoortgangen",
                column: "RondeId");

            migrationBuilder.CreateIndex(
                name: "IX_teamRondeVoortgangen_TeamId_RondeId",
                table: "teamRondeVoortgangen",
                columns: new[] { "TeamId", "RondeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "teamRondeVoortgangen");
        }
    }
}
