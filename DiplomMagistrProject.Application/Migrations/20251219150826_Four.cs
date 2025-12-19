using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DiplomMagistrProject.Application.Migrations
{
    /// <inheritdoc />
    public partial class Four : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GPUs_GPUPrices_PriceID",
                table: "GPUs");

            migrationBuilder.DropTable(
                name: "GPUPrices");

            migrationBuilder.DropIndex(
                name: "IX_GPUs_PriceID",
                table: "GPUs");

            migrationBuilder.DropColumn(
                name: "PriceID",
                table: "GPUs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PriceID",
                table: "GPUs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "GPUPrices",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ScoreFive = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFour = table.Column<double>(type: "double precision", nullable: false),
                    ScoreOne = table.Column<double>(type: "double precision", nullable: false),
                    ScoreThree = table.Column<double>(type: "double precision", nullable: false),
                    ScoreTwo = table.Column<double>(type: "double precision", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPUPrices", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GPUs_PriceID",
                table: "GPUs",
                column: "PriceID");

            migrationBuilder.AddForeignKey(
                name: "FK_GPUs_GPUPrices_PriceID",
                table: "GPUs",
                column: "PriceID",
                principalTable: "GPUPrices",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
