using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupplyForge.Migrations
{
    /// <inheritdoc />
    public partial class AddedTrackingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Latitude",
                table: "Telemetries",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Longitude",
                table: "Telemetries",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Telemetries");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Telemetries");
        }
    }
}
