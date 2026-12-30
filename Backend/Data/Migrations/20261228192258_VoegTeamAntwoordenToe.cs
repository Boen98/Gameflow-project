using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauarntMinimalApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class VoegTeamAntwoordenToe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "teamAntwoorden",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    VraagId = table.Column<int>(type: "int", nullable: false),
                    Waarde = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teamAntwoorden", x => x.Id);
                    table.ForeignKey(
                        name: "FK_teamAntwoorden_teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_teamAntwoorden_vragen_VraagId",
                        column: x => x.VraagId,
                        principalTable: "vragen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_teamAntwoorden_TeamId_VraagId",
                table: "teamAntwoorden",
                columns: new[] { "TeamId", "VraagId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_teamAntwoorden_VraagId",
                table: "teamAntwoorden",
                column: "VraagId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "teamAntwoorden");
        }
    }
}
