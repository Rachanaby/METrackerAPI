using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace METraker.Migrations
{
    /// <inheritdoc />
    public partial class AddMonthlyBudgetTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MonthYear",
                table: "MonthlyBudgets");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "MonthlyBudgets",
                newName: "Year");

            migrationBuilder.AddColumn<int>(
                name: "Month",
                table: "MonthlyBudgets",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Month",
                table: "MonthlyBudgets");

            migrationBuilder.RenameColumn(
                name: "Year",
                table: "MonthlyBudgets",
                newName: "UserId");

            migrationBuilder.AddColumn<string>(
                name: "MonthYear",
                table: "MonthlyBudgets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
