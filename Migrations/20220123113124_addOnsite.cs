using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

namespace made_api.Migrations
{
    public partial class addOnsite : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OnSite",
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
                    ClientId = table.Column<int>(nullable: true),
                    PatientId = table.Column<int>(nullable: true),
                    QueueNumber = table.Column<int>(nullable: true),
                    Room = table.Column<string>(maxLength: 25, nullable: false),
                    Remark = table.Column<string>(nullable: true),
                    Deleted = table.Column<bool>(nullable: false),
                    OnSiteId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnSite", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OnSite_Client_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Client",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnSite_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnSite_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnSite_OnSite_OnSiteId",
                        column: x => x.OnSiteId,
                        principalTable: "OnSite",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnSite_Patient_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Signalement_OnSiteId",
                table: "Signalement",
                column: "OnSiteId");

            migrationBuilder.CreateIndex(
                name: "IX_OnSite_ClientId",
                table: "OnSite",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_OnSite_CreatedBy",
                table: "OnSite",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_OnSite_ModifiedBy",
                table: "OnSite",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_OnSite_OnSiteId",
                table: "OnSite",
                column: "OnSiteId");

            migrationBuilder.CreateIndex(
                name: "IX_OnSite_PatientId",
                table: "OnSite",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Signalement_OnSite_OnSiteId",
                table: "Signalement",
                column: "OnSiteId",
                principalTable: "OnSite",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Signalement_OnSite_OnSiteId",
                table: "Signalement");

            migrationBuilder.DropTable(
                name: "OnSite");

            migrationBuilder.DropIndex(
                name: "IX_Signalement_OnSiteId",
                table: "Signalement");
        }
    }
}
