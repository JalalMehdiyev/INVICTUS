using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace İnvictus.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChangeUserSettingsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AiAnalysis",
                table: "UserSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EmailReports",
                table: "UserSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MeasurementUnit",
                table: "UserSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "PublicProfile",
                table: "UserSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiAnalysis",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "EmailReports",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "MeasurementUnit",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "PublicProfile",
                table: "UserSettings");
        }
    }
}
