using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace İnvictus.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class HabitTableChanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Habits",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Habits");
        }
    }
}
