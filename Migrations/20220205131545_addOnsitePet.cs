using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

namespace made_api.Migrations
{
    public partial class addOnsitePet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OnSitePet",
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
                    OnSiteId = table.Column<int>(nullable: false),
                    PatientId = table.Column<int>(nullable: false),
                    PetName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnSitePet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OnSitePet_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnSitePet_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OnSitePet_OnSite_OnSiteId",
                        column: x => x.OnSiteId,
                        principalTable: "OnSite",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OnSitePet_Patient_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OnSitePet_CreatedBy",
                table: "OnSitePet",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_OnSitePet_ModifiedBy",
                table: "OnSitePet",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_OnSitePet_OnSiteId",
                table: "OnSitePet",
                column: "OnSiteId");

            migrationBuilder.CreateIndex(
                name: "IX_OnSitePet_PatientId",
                table: "OnSitePet",
                column: "PatientId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OnSitePet");
        }
    }
}
