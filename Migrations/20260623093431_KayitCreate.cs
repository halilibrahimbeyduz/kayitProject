using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace kayitProject.Migrations
{
    /// <inheritdoc />
    public partial class KayitCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Turlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TurAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TurTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Odalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OdaNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false),
                    TurId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odalar_Turlar_TurId",
                        column: x => x.TurId,
                        principalTable: "Turlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kayit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TcKimlik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasaportNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TurAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TurTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TurGun = table.Column<int>(type: "int", nullable: false),
                    GrupHocasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KayitIli = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReferansAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReferansTel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OdaTipi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KisiSayisi = table.Column<int>(type: "int", nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HediyelikEsya = table.Column<bool>(type: "bit", nullable: false),
                    PasaportTeslim = table.Column<bool>(type: "bit", nullable: false),
                    HarcPulu = table.Column<bool>(type: "bit", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TurId = table.Column<int>(type: "int", nullable: true),
                    OdaId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kayit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kayit_Odalar_OdaId",
                        column: x => x.OdaId,
                        principalTable: "Odalar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Kayit_Turlar_TurId",
                        column: x => x.TurId,
                        principalTable: "Turlar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kayit_OdaId",
                table: "Kayit",
                column: "OdaId");

            migrationBuilder.CreateIndex(
                name: "IX_Kayit_TurId",
                table: "Kayit",
                column: "TurId");

            migrationBuilder.CreateIndex(
                name: "IX_Odalar_TurId",
                table: "Odalar",
                column: "TurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kayit");

            migrationBuilder.DropTable(
                name: "Odalar");

            migrationBuilder.DropTable(
                name: "Turlar");
        }
    }
}
