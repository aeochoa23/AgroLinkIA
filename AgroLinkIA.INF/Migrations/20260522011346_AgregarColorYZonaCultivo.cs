using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgroLinkIA.INF.Migrations
{
    /// <inheritdoc />
    public partial class AgregarColorYZonaCultivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ColorHex",
                table: "Cultivos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ZonaGeografica",
                table: "Cultivos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ColorHex",
                table: "Cultivos");

            migrationBuilder.DropColumn(
                name: "ZonaGeografica",
                table: "Cultivos");
        }
    }
}
