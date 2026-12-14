using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SvnrValidierungsTool.Data.Migrations
{
    /// <inheritdoc />
    public partial class ErstelleSvnrPruefungen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SvnrPruefungen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Svnr = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Geburtsdatum = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    IstGueltig = table.Column<bool>(type: "INTEGER", nullable: false),
                    Fehlerbeschreibung = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    QrCodeDaten = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ValidiertAm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ErstelltAm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GeaendertAm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SvnrPruefungen", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SvnrPruefungen_ValidiertAm",
                table: "SvnrPruefungen",
                column: "ValidiertAm");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SvnrPruefungen");
        }
    }
}
