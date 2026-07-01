using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kayitProject.Migrations
{
    /// <inheritdoc />
    public partial class OdaTipiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OdaTipi",
                table: "Odalar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OdaTipi",
                table: "Odalar");
        }
    }
}
