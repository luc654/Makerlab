using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Makerlab.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReserveringen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reserveringen",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    userId = table.Column<int>(type: "INTEGER", nullable: false),
                    apparaatId = table.Column<int>(type: "INTEGER", nullable: false),
                    beginTijd = table.Column<DateTime>(type: "TEXT", nullable: false),
                    eindTijd = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reserveringen", x => x.id);
                    table.ForeignKey(
                        name: "FK_Reserveringen_Apparaten_apparaatId",
                        column: x => x.apparaatId,
                        principalTable: "Apparaten",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reserveringen_apparaatId",
                table: "Reserveringen",
                column: "apparaatId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reserveringen");
        }
    }
}
