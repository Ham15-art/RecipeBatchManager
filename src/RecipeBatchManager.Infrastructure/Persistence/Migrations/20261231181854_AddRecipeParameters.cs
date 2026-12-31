using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeBatchManager.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRecipeParameters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MixingTimeMinutes",
                table: "RecipeVersion",
                type: "int",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<decimal>(
                name: "TargetTemperature",
                table: "RecipeVersion",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 60m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MixingTimeMinutes",
                table: "RecipeVersion");

            migrationBuilder.DropColumn(
                name: "TargetTemperature",
                table: "RecipeVersion");
        }
    }
}
