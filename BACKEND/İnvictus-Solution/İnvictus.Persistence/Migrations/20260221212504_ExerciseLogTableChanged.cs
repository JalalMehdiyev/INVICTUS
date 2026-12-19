using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace İnvictus.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ExerciseLogTableChanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Sets",
                table: "ExerciseLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Sets",
                table: "ExerciseLogs");
        }
    }
}
