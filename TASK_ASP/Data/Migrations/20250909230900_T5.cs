using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TASK_ASP.Data.Migrations
{
    /// <inheritdoc />
    public partial class T5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "year",
                table: "Product",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "year",
                table: "Product");
        }
    }
}
