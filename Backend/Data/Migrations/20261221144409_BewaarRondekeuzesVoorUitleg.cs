using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauarntMinimalApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class BewaarRondekeuzesVoorUitleg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "KeuzesJson",
                table: "TeamRondeResultaten",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KeuzesJson",
                table: "TeamRondeResultaten");
        }
    }
}
