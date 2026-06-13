using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace made_api.Migrations
{
    public partial class notification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdditionalTreatmentRecommendation",
                table: "Signalement",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Anorexia",
                table: "Signalement",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Dehydration",
                table: "Signalement",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Diarhea",
                table: "Signalement",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneralCondition",
                table: "Signalement",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ImmuneBoostered",
                table: "Signalement",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Infused",
                table: "Signalement",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SkinStatus",
                table: "Signalement",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Vomit",
                table: "Signalement",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VuStatus",
                table: "Signalement",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SignalementNotification",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    CreatedBy = table.Column<string>(nullable: true),
                    CreatedByName = table.Column<string>(nullable: true),
                    ModifiedAt = table.Column<DateTime>(nullable: false),
                    ModifiedBy = table.Column<string>(nullable: true),
                    ModifiedByName = table.Column<string>(nullable: true),
                    Title = table.Column<string>(maxLength: 80, nullable: true),
                    Content = table.Column<string>(nullable: true),
                    ResolvedAt = table.Column<DateTime>(nullable: true),
                    Status = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignalementNotification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SignalementNotification_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SignalementNotification_Signalement_Id",
                        column: x => x.Id,
                        principalTable: "Signalement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SignalementNotification_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SignalementNotification_CreatedBy",
                table: "SignalementNotification",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_SignalementNotification_ModifiedBy",
                table: "SignalementNotification",
                column: "ModifiedBy");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SignalementNotification");

            migrationBuilder.DropColumn(
                name: "AdditionalTreatmentRecommendation",
                table: "Signalement");

            migrationBuilder.DropColumn(
                name: "Anorexia",
                table: "Signalement");

            migrationBuilder.DropColumn(
                name: "Dehydration",
                table: "Signalement");

            migrationBuilder.DropColumn(
                name: "Diarhea",
                table: "Signalement");

            migrationBuilder.DropColumn(
                name: "GeneralCondition",
                table: "Signalement");

            migrationBuilder.DropColumn(
                name: "ImmuneBoostered",
                table: "Signalement");

            migrationBuilder.DropColumn(
                name: "Infused",
                table: "Signalement");

            migrationBuilder.DropColumn(
                name: "SkinStatus",
                table: "Signalement");

            migrationBuilder.DropColumn(
                name: "Vomit",
                table: "Signalement");

            migrationBuilder.DropColumn(
                name: "VuStatus",
                table: "Signalement");
        }
    }
}
