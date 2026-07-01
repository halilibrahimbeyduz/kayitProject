using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kayitProject.Migrations
{
    /// <inheritdoc />
    public partial class OdaAciklama : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "Odalar",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "Odalar");
        }
    }
}
