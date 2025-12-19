using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiplomMagistrProject.Application.Migrations
{
    /// <inheritdoc />
    public partial class Second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasBanUserRight",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "HasCreateItemRight",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "HasCreateUserRight",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "HasRemoveItemRight",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "HasRemoveUserRight",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "HasViewHiddenRight",
                table: "Roles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasBanUserRight",
                table: "Roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasCreateItemRight",
                table: "Roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasCreateUserRight",
                table: "Roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasRemoveItemRight",
                table: "Roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasRemoveUserRight",
                table: "Roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasViewHiddenRight",
                table: "Roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
