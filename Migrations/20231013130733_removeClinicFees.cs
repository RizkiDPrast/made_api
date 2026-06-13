using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

namespace made_api.Migrations
{
    public partial class removeClinicFees : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClinicFee");

            migrationBuilder.DropColumn(
                name: "ClinicFee",
                table: "Signalement");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ClinicFee",
                table: "Signalement",
                type: "decimal(18, 2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "ClinicFee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedBy = table.Column<string>(type: "varchar(256)", nullable: true),
                    CreatedByName = table.Column<string>(type: "text", nullable: true),
                    Fee = table.Column<decimal>(type: "decimal(18, 2)", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    ModifiedBy = table.Column<string>(type: "varchar(256)", nullable: true),
                    ModifiedByName = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    OnSiteId = table.Column<int>(type: "int", nullable: true),
                    SignalementId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicFee", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClinicFee_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClinicFee_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicFee_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicFee_OnSite_OnSiteId",
                        column: x => x.OnSiteId,
                        principalTable: "OnSite",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClinicFee_Signalement_SignalementId",
                        column: x => x.SignalementId,
                        principalTable: "Signalement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicFee_ClientId",
                table: "ClinicFee",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicFee_CreatedBy",
                table: "ClinicFee",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicFee_ModifiedBy",
                table: "ClinicFee",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicFee_OnSiteId",
                table: "ClinicFee",
                column: "OnSiteId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicFee_SignalementId",
                table: "ClinicFee",
                column: "SignalementId");
        }
    }
}
