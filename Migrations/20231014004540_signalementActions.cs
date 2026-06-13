using Microsoft.EntityFrameworkCore.Migrations;

namespace made_api.Migrations
{
    public partial class signalementActions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
    name: "ActionName",
    table: "Vet",
    nullable: false,
    defaultValue: "Outpatient");

            migrationBuilder.CreateCheckConstraint(
                name: "CHK_VALID_SIG_ACTIONS",
                table: "Vet",
                sql: "ActionName in ('Outpatient','Inpatient','Laboratory','Xray','Usg','Surgery')");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CHK_VALID_SIG_ACTIONS",
                table: "Vet");

            migrationBuilder.DropColumn(
                name: "ActionName",
                table: "Vet");
        }
    }
}
