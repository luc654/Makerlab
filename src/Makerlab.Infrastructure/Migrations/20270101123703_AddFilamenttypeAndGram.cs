using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Makerlab.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFilamenttypeAndGram : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "gramFilament",
                table: "Reserveringen",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "kosten",
                table: "Reserveringen",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gramFilament",
                table: "Reserveringen");

            migrationBuilder.DropColumn(
                name: "kosten",
                table: "Reserveringen");
        }
    }
}
