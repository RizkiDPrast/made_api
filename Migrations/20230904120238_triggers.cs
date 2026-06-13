using made_api.Data;
using Microsoft.EntityFrameworkCore.Migrations;

namespace made_api.Migrations
{
    public partial class triggers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(ApplicationDbContext.RawSqlTriggerData().ReceiptTriggerOnSaleAfterInsert);
            migrationBuilder.Sql(ApplicationDbContext.RawSqlTriggerData().ReceiptTriggerOnDepositAfterInsert);
            migrationBuilder.Sql(ApplicationDbContext.RawSqlTriggerData().UpdateClientPetsCount);
            migrationBuilder.Sql(ApplicationDbContext.RawSqlTriggerData().UpdateClientTotalSpents);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(ApplicationDbContext.RawSqlTriggerData().DropTriggers);
        }
    }
}
