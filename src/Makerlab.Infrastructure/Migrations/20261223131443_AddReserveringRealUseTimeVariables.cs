using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Makerlab.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReserveringRealUseTimeVariables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "werkelijkBegin",
                table: "Reserveringen",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "werkelijkEind",
                table: "Reserveringen",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "werkelijkBegin",
                table: "Reserveringen");

            migrationBuilder.DropColumn(
                name: "werkelijkEind",
                table: "Reserveringen");
        }
    }
}
