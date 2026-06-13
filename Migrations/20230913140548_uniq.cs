using Microsoft.EntityFrameworkCore.Migrations;

namespace made_api.Migrations
{
    public partial class uniq : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ReceiptCode",
                table: "Sale",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "InvoiceNumber",
                table: "Purchase",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DepositCode",
                table: "DepositTransaction",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sale_ReceiptCode",
                table: "Sale",
                column: "ReceiptCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_InvoiceNumber",
                table: "Purchase",
                column: "InvoiceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_Sku",
                table: "Product",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DepositTransaction_DepositCode",
                table: "DepositTransaction",
                column: "DepositCode",
                unique: true);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sale_ReceiptCode",
                table: "Sale");

            migrationBuilder.DropIndex(
                name: "IX_Purchase_InvoiceNumber",
                table: "Purchase");

            migrationBuilder.DropIndex(
                name: "IX_Product_Sku",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_DepositTransaction_DepositCode",
                table: "DepositTransaction");

            migrationBuilder.AlterColumn<string>(
                name: "ReceiptCode",
                table: "Sale",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "InvoiceNumber",
                table: "Purchase",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DepositCode",
                table: "DepositTransaction",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
