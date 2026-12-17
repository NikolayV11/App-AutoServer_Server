using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModelAuto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "generations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_generations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "models_auto",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ManufacturerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Generation = table.Column<int>(type: "integer", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_models_auto", x => x.Id);
                    table.CheckConstraint("CK_ModelAuto_Dates_Order", "\"EndDate\" IS NULL OR \"EndDate\" >= \"StartDate\"");
                    table.CheckConstraint("CK_ModelAuto_Model_MinLength", "length(trim(\"Model\")) >= 3");
                    table.ForeignKey(
                        name: "FK_models_auto_generations_Generation",
                        column: x => x.Generation,
                        principalTable: "generations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_models_auto_manufacturers_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalTable: "manufacturers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "generations",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 0, "None" },
                    { 1, "I" },
                    { 2, "II" },
                    { 3, "III" },
                    { 4, "IV" },
                    { 5, "V" },
                    { 6, "VI" },
                    { 7, "VII" },
                    { 8, "VIII" },
                    { 9, "IX" },
                    { 10, "X" },
                    { 11, "XI" },
                    { 12, "XII" },
                    { 13, "XIII" },
                    { 14, "XIV" },
                    { 15, "XV" },
                    { 16, "XVI" },
                    { 17, "XVII" },
                    { 18, "XVIII" },
                    { 19, "XIX" },
                    { 20, "XX" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_models_auto_Generation",
                table: "models_auto",
                column: "Generation");

            migrationBuilder.CreateIndex(
                name: "IX_models_auto_ManufacturerId_Model_Generation",
                table: "models_auto",
                columns: new[] { "ManufacturerId", "Model", "Generation" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "models_auto");

            migrationBuilder.DropTable(
                name: "generations");
        }
    }
}
