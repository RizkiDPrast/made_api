using Microsoft.EntityFrameworkCore.Migrations;

namespace made_api.Migrations
{
    public partial class addPetNotes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TotalSale_Signalement_SignalementId",
                table: "TotalSale");

            migrationBuilder.DropIndex(
                name: "IX_TotalSale_SignalementId",
                table: "TotalSale");

            migrationBuilder.DropColumn(
                name: "Fee",
                table: "TotalSale");

            migrationBuilder.DropColumn(
                name: "SignalementId",
                table: "TotalSale");

            migrationBuilder.AddColumn<decimal>(
                name: "Total",
                table: "TotalSale",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Patient",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Total",
                table: "TotalSale");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Patient");

            migrationBuilder.AddColumn<decimal>(
                name: "Fee",
                table: "TotalSale",
                type: "decimal(18, 2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SignalementId",
                table: "TotalSale",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TotalSale_SignalementId",
                table: "TotalSale",
                column: "SignalementId");

            migrationBuilder.AddForeignKey(
                name: "FK_TotalSale_Signalement_SignalementId",
                table: "TotalSale",
                column: "SignalementId",
                principalTable: "Signalement",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
