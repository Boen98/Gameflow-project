using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauarntMinimalApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class BewaarRestauranttypeBijRonderesultaat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RestauranttypeId",
                table: "ronderesultaten",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ronderesultaten_RestauranttypeId",
                table: "ronderesultaten",
                column: "RestauranttypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ronderesultaten_Restauranttypes_RestauranttypeId",
                table: "ronderesultaten",
                column: "RestauranttypeId",
                principalTable: "Restauranttypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ronderesultaten_Restauranttypes_RestauranttypeId",
                table: "ronderesultaten");

            migrationBuilder.DropIndex(
                name: "IX_ronderesultaten_RestauranttypeId",
                table: "ronderesultaten");

            migrationBuilder.DropColumn(
                name: "RestauranttypeId",
                table: "ronderesultaten");
        }
    }
}
