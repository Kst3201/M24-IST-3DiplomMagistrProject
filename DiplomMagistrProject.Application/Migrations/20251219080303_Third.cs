using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DiplomMagistrProject.Application.Migrations
{
    /// <inheritdoc />
    public partial class Third : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ScoreFive",
                table: "VideoCards");

            migrationBuilder.DropColumn(
                name: "ScoreFour",
                table: "VideoCards");

            migrationBuilder.DropColumn(
                name: "ScoreOne",
                table: "VideoCards");

            migrationBuilder.DropColumn(
                name: "ScoreThree",
                table: "VideoCards");

            migrationBuilder.DropColumn(
                name: "ScoreTwo",
                table: "VideoCards");

            migrationBuilder.DropColumn(
                name: "ScoreFive",
                table: "RAMs");

            migrationBuilder.DropColumn(
                name: "ScoreFour",
                table: "RAMs");

            migrationBuilder.DropColumn(
                name: "ScoreOne",
                table: "RAMs");

            migrationBuilder.DropColumn(
                name: "ScoreThree",
                table: "RAMs");

            migrationBuilder.DropColumn(
                name: "ScoreTwo",
                table: "RAMs");

            migrationBuilder.DropColumn(
                name: "ScoreFive",
                table: "PCs");

            migrationBuilder.DropColumn(
                name: "ScoreFour",
                table: "PCs");

            migrationBuilder.DropColumn(
                name: "ScoreOne",
                table: "PCs");

            migrationBuilder.DropColumn(
                name: "ScoreThree",
                table: "PCs");

            migrationBuilder.DropColumn(
                name: "ScoreTwo",
                table: "PCs");

            migrationBuilder.DropColumn(
                name: "ScoreFive",
                table: "Motherboards");

            migrationBuilder.DropColumn(
                name: "ScoreFour",
                table: "Motherboards");

            migrationBuilder.DropColumn(
                name: "ScoreOne",
                table: "Motherboards");

            migrationBuilder.DropColumn(
                name: "ScoreThree",
                table: "Motherboards");

            migrationBuilder.DropColumn(
                name: "ScoreTwo",
                table: "Motherboards");

            migrationBuilder.DropColumn(
                name: "ScoreFive",
                table: "GPUs");

            migrationBuilder.DropColumn(
                name: "ScoreFour",
                table: "GPUs");

            migrationBuilder.DropColumn(
                name: "ScoreOne",
                table: "GPUs");

            migrationBuilder.DropColumn(
                name: "ScoreThree",
                table: "GPUs");

            migrationBuilder.DropColumn(
                name: "ScoreTwo",
                table: "GPUs");

            migrationBuilder.DropColumn(
                name: "ScoreFive",
                table: "Drives");

            migrationBuilder.DropColumn(
                name: "ScoreFour",
                table: "Drives");

            migrationBuilder.DropColumn(
                name: "ScoreOne",
                table: "Drives");

            migrationBuilder.DropColumn(
                name: "ScoreThree",
                table: "Drives");

            migrationBuilder.DropColumn(
                name: "ScoreTwo",
                table: "Drives");

            migrationBuilder.DropColumn(
                name: "ScoreFive",
                table: "CPUs");

            migrationBuilder.DropColumn(
                name: "ScoreFour",
                table: "CPUs");

            migrationBuilder.DropColumn(
                name: "ScoreOne",
                table: "CPUs");

            migrationBuilder.DropColumn(
                name: "ScoreThree",
                table: "CPUs");

            migrationBuilder.DropColumn(
                name: "ScoreTwo",
                table: "CPUs");

            migrationBuilder.AddColumn<int>(
                name: "PriceID",
                table: "VideoCards",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PriceID",
                table: "RAMs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PriceID",
                table: "Motherboards",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PriceID",
                table: "GPUs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PriceID",
                table: "Drives",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PriceID",
                table: "CPUs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CPUPrices",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ScoreOne = table.Column<double>(type: "double precision", nullable: false),
                    ScoreTwo = table.Column<double>(type: "double precision", nullable: false),
                    ScoreThree = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFour = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFive = table.Column<double>(type: "double precision", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CPUPrices", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "DrivePrices",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ScoreOne = table.Column<double>(type: "double precision", nullable: false),
                    ScoreTwo = table.Column<double>(type: "double precision", nullable: false),
                    ScoreThree = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFour = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFive = table.Column<double>(type: "double precision", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DrivePrices", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "GPUPrices",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ScoreOne = table.Column<double>(type: "double precision", nullable: false),
                    ScoreTwo = table.Column<double>(type: "double precision", nullable: false),
                    ScoreThree = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFour = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFive = table.Column<double>(type: "double precision", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPUPrices", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MBPrices",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ScoreOne = table.Column<double>(type: "double precision", nullable: false),
                    ScoreTwo = table.Column<double>(type: "double precision", nullable: false),
                    ScoreThree = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFour = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFive = table.Column<double>(type: "double precision", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MBPrices", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "RAMPrices",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ScoreOne = table.Column<double>(type: "double precision", nullable: false),
                    ScoreTwo = table.Column<double>(type: "double precision", nullable: false),
                    ScoreThree = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFour = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFive = table.Column<double>(type: "double precision", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RAMPrices", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "VCPrices",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityAlwaysColumn),
                    ScoreOne = table.Column<double>(type: "double precision", nullable: false),
                    ScoreTwo = table.Column<double>(type: "double precision", nullable: false),
                    ScoreThree = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFour = table.Column<double>(type: "double precision", nullable: false),
                    ScoreFive = table.Column<double>(type: "double precision", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VCPrices", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VideoCards_PriceID",
                table: "VideoCards",
                column: "PriceID");

            migrationBuilder.CreateIndex(
                name: "IX_RAMs_PriceID",
                table: "RAMs",
                column: "PriceID");

            migrationBuilder.CreateIndex(
                name: "IX_Motherboards_PriceID",
                table: "Motherboards",
                column: "PriceID");

            migrationBuilder.CreateIndex(
                name: "IX_GPUs_PriceID",
                table: "GPUs",
                column: "PriceID");

            migrationBuilder.CreateIndex(
                name: "IX_Drives_PriceID",
                table: "Drives",
                column: "PriceID");

            migrationBuilder.CreateIndex(
                name: "IX_CPUs_PriceID",
                table: "CPUs",
                column: "PriceID");

            migrationBuilder.AddForeignKey(
                name: "FK_CPUs_CPUPrices_PriceID",
                table: "CPUs",
                column: "PriceID",
                principalTable: "CPUPrices",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Drives_DrivePrices_PriceID",
                table: "Drives",
                column: "PriceID",
                principalTable: "DrivePrices",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GPUs_GPUPrices_PriceID",
                table: "GPUs",
                column: "PriceID",
                principalTable: "GPUPrices",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Motherboards_MBPrices_PriceID",
                table: "Motherboards",
                column: "PriceID",
                principalTable: "MBPrices",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RAMs_RAMPrices_PriceID",
                table: "RAMs",
                column: "PriceID",
                principalTable: "RAMPrices",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VideoCards_VCPrices_PriceID",
                table: "VideoCards",
                column: "PriceID",
                principalTable: "VCPrices",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CPUs_CPUPrices_PriceID",
                table: "CPUs");

            migrationBuilder.DropForeignKey(
                name: "FK_Drives_DrivePrices_PriceID",
                table: "Drives");

            migrationBuilder.DropForeignKey(
                name: "FK_GPUs_GPUPrices_PriceID",
                table: "GPUs");

            migrationBuilder.DropForeignKey(
                name: "FK_Motherboards_MBPrices_PriceID",
                table: "Motherboards");

            migrationBuilder.DropForeignKey(
                name: "FK_RAMs_RAMPrices_PriceID",
                table: "RAMs");

            migrationBuilder.DropForeignKey(
                name: "FK_VideoCards_VCPrices_PriceID",
                table: "VideoCards");

            migrationBuilder.DropTable(
                name: "CPUPrices");

            migrationBuilder.DropTable(
                name: "DrivePrices");

            migrationBuilder.DropTable(
                name: "GPUPrices");

            migrationBuilder.DropTable(
                name: "MBPrices");

            migrationBuilder.DropTable(
                name: "RAMPrices");

            migrationBuilder.DropTable(
                name: "VCPrices");

            migrationBuilder.DropIndex(
                name: "IX_VideoCards_PriceID",
                table: "VideoCards");

            migrationBuilder.DropIndex(
                name: "IX_RAMs_PriceID",
                table: "RAMs");

            migrationBuilder.DropIndex(
                name: "IX_Motherboards_PriceID",
                table: "Motherboards");

            migrationBuilder.DropIndex(
                name: "IX_GPUs_PriceID",
                table: "GPUs");

            migrationBuilder.DropIndex(
                name: "IX_Drives_PriceID",
                table: "Drives");

            migrationBuilder.DropIndex(
                name: "IX_CPUs_PriceID",
                table: "CPUs");

            migrationBuilder.DropColumn(
                name: "PriceID",
                table: "VideoCards");

            migrationBuilder.DropColumn(
                name: "PriceID",
                table: "RAMs");

            migrationBuilder.DropColumn(
                name: "PriceID",
                table: "Motherboards");

            migrationBuilder.DropColumn(
                name: "PriceID",
                table: "GPUs");

            migrationBuilder.DropColumn(
                name: "PriceID",
                table: "Drives");

            migrationBuilder.DropColumn(
                name: "PriceID",
                table: "CPUs");

            migrationBuilder.AddColumn<double>(
                name: "ScoreFive",
                table: "VideoCards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFour",
                table: "VideoCards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreOne",
                table: "VideoCards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreThree",
                table: "VideoCards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreTwo",
                table: "VideoCards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFive",
                table: "RAMs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFour",
                table: "RAMs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreOne",
                table: "RAMs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreThree",
                table: "RAMs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreTwo",
                table: "RAMs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFive",
                table: "PCs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFour",
                table: "PCs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreOne",
                table: "PCs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreThree",
                table: "PCs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreTwo",
                table: "PCs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFive",
                table: "Motherboards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFour",
                table: "Motherboards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreOne",
                table: "Motherboards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreThree",
                table: "Motherboards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreTwo",
                table: "Motherboards",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFive",
                table: "GPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFour",
                table: "GPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreOne",
                table: "GPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreThree",
                table: "GPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreTwo",
                table: "GPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFive",
                table: "Drives",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFour",
                table: "Drives",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreOne",
                table: "Drives",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreThree",
                table: "Drives",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreTwo",
                table: "Drives",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFive",
                table: "CPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreFour",
                table: "CPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreOne",
                table: "CPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreThree",
                table: "CPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ScoreTwo",
                table: "CPUs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
