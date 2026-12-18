using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModelGeneration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_models_auto_generations_Generation",
                table: "models_auto");

            migrationBuilder.DropIndex(
                name: "IX_models_auto_Generation",
                table: "models_auto");

            migrationBuilder.DropIndex(
                name: "IX_models_auto_ManufacturerId_Model_Generation",
                table: "models_auto");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ModelAuto_Dates_Order",
                table: "models_auto");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "models_auto");

            migrationBuilder.DropColumn(
                name: "Generation",
                table: "models_auto");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "models_auto");

            migrationBuilder.CreateTable(
                name: "models_generations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ModelAutoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Generation = table.Column<int>(type: "integer", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_models_generations", x => x.Id);
                    table.CheckConstraint("CK_ModelAuto_Dates_Order", "\"EndDate\" IS NULL OR \"EndDate\" >= \"StartDate\"");
                    table.ForeignKey(
                        name: "FK_models_generations_generations_Generation",
                        column: x => x.Generation,
                        principalTable: "generations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_models_generations_models_auto_ModelAutoId",
                        column: x => x.ModelAutoId,
                        principalTable: "models_auto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_models_auto_ManufacturerId_Model",
                table: "models_auto",
                columns: new[] { "ManufacturerId", "Model" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_models_generations_Generation",
                table: "models_generations",
                column: "Generation");

            migrationBuilder.CreateIndex(
                name: "IX_models_generations_ModelAutoId",
                table: "models_generations",
                column: "ModelAutoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "models_generations");

            migrationBuilder.DropIndex(
                name: "IX_models_auto_ManufacturerId_Model",
                table: "models_auto");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "models_auto",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Generation",
                table: "models_auto",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "StartDate",
                table: "models_auto",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.CreateIndex(
                name: "IX_models_auto_Generation",
                table: "models_auto",
                column: "Generation");

            migrationBuilder.CreateIndex(
                name: "IX_models_auto_ManufacturerId_Model_Generation",
                table: "models_auto",
                columns: new[] { "ManufacturerId", "Model", "Generation" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_ModelAuto_Dates_Order",
                table: "models_auto",
                sql: "\"EndDate\" IS NULL OR \"EndDate\" >= \"StartDate\"");

            migrationBuilder.AddForeignKey(
                name: "FK_models_auto_generations_Generation",
                table: "models_auto",
                column: "Generation",
                principalTable: "generations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
