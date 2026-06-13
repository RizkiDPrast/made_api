using made_api.Data;
using Microsoft.EntityFrameworkCore.Migrations;

namespace made_api.Migrations
{
    public partial class updateTrigger : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            drop trigger TRG_UPDATE_CLIENT_PET_COUNT_AFTER_INS;
            drop trigger TRG_UPDATE_CLIENT_PET_COUNT_BEFORE_DEL;
            drop trigger TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_INSERT;
            drop trigger TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_UPDATE;
            drop trigger TRG_UPDATE_CLIENT_TOTAL_SALES_BEFORE_DELETE;
            ");


            migrationBuilder.Sql(ApplicationDbContext.RawSqlTriggerData().UpdateClientPetsCount);
            migrationBuilder.Sql(ApplicationDbContext.RawSqlTriggerData().UpdateClientTotalSpents);

            migrationBuilder.Sql(ApplicationDbContext.RawSqlTriggerData().NormalizeClientTotalPetsCount);
            migrationBuilder.Sql(ApplicationDbContext.RawSqlTriggerData().NormalizeClientTotaSpent);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
