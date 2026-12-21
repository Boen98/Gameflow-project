using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauarntMinimalApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class VoegRestaurantSpelToe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Eventfactor",
                table: "rondes",
                type: "decimal(3,2)",
                precision: 3,
                scale: 2,
                nullable: false,
                defaultValue: 1m);

            migrationBuilder.CreateTable(
                name: "TeamSpellen",
                columns: table => new
                {
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    Restauranttype = table.Column<int>(type: "int", nullable: false),
                    Hoofddoel = table.Column<int>(type: "int", nullable: false),
                    Strategie = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamSpellen", x => x.TeamId);
                    table.ForeignKey(
                        name: "FK_TeamSpellen_teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeamRondeResultaten",
                columns: table => new
                {
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    Nummer = table.Column<int>(type: "int", nullable: false),
                    Omzet = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Kosten = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Kas = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Klanttevredenheid = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    Personeelstevredenheid = table.Column<decimal>(type: "decimal(28,24)", precision: 28, scale: 24, nullable: false),
                    Marketingbereik = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Reputatie = table.Column<decimal>(type: "decimal(28,24)", precision: 28, scale: 24, nullable: false),
                    StrategieControleA = table.Column<bool>(type: "bit", nullable: false),
                    StrategieControleB = table.Column<bool>(type: "bit", nullable: false),
                    Vraag = table.Column<int>(type: "int", nullable: false),
                    Capaciteit = table.Column<int>(type: "int", nullable: false),
                    Verkoop = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamRondeResultaten", x => new { x.TeamId, x.Nummer });
                    table.ForeignKey(
                        name: "FK_TeamRondeResultaten_TeamSpellen_TeamId",
                        column: x => x.TeamId,
                        principalTable: "TeamSpellen",
                        principalColumn: "TeamId",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeamRondeResultaten");

            migrationBuilder.DropTable(
                name: "TeamSpellen");

            migrationBuilder.DropColumn(
                name: "Eventfactor",
                table: "rondes");
        }
    }
}
