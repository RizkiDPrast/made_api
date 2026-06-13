using Microsoft.EntityFrameworkCore.Migrations;

namespace made_api.Migrations
{
    public partial class clientTotalSales : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TotalPets",
                table: "Client",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalSales",
                table: "Client",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalPets",
                table: "Client");

            migrationBuilder.DropColumn(
                name: "TotalSales",
                table: "Client");
        }
    }
}
