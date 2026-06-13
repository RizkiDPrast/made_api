using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

namespace made_api.Migrations
{
    public partial class p1addTotalSale : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ClinicFee",
                table: "Signalement",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "ClinicFee",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    ClientId = table.Column<int>(nullable: false),
                    SignalementId = table.Column<int>(nullable: true),
                    OnSiteId = table.Column<int>(nullable: true),
                    Fee = table.Column<decimal>(nullable: false),
                    Notes = table.Column<string>(nullable: true)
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

            migrationBuilder.CreateTable(
                name: "TotalSale",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    ClientId = table.Column<int>(nullable: false),
                    SignalementId = table.Column<int>(nullable: true),
                    OnSiteId = table.Column<int>(nullable: true),
                    Fee = table.Column<decimal>(nullable: false),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TotalSale", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TotalSale_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TotalSale_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TotalSale_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TotalSale_OnSite_OnSiteId",
                        column: x => x.OnSiteId,
                        principalTable: "OnSite",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TotalSale_Signalement_SignalementId",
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

            migrationBuilder.CreateIndex(
                name: "IX_TotalSale_ClientId",
                table: "TotalSale",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_TotalSale_CreatedBy",
                table: "TotalSale",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TotalSale_ModifiedBy",
                table: "TotalSale",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TotalSale_OnSiteId",
                table: "TotalSale",
                column: "OnSiteId");

            migrationBuilder.CreateIndex(
                name: "IX_TotalSale_SignalementId",
                table: "TotalSale",
                column: "SignalementId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClinicFee");

            migrationBuilder.DropTable(
                name: "TotalSale");

            migrationBuilder.DropColumn(
                name: "ClinicFee",
                table: "Signalement");
        }
    }
}
