using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiplomMagistrProject.Application.Migrations
{
    /// <inheritdoc />
    public partial class AddRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "ID", "Name" },
                values: new object[,]
                {
                    { 1, "admin" },
                    { 2, "guest" }
                }); 
            
            migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('\"Roles\"', 'ID'), coalesce(max(\"ID\"), 1)) FROM \"Roles\";");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
               table: "Roles",
               keyColumn: "ID",
               keyValues: new object[] { 1, 2});
        }
    }
}
