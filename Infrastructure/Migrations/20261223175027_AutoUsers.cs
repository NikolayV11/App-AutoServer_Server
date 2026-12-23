using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AutoUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "car_body_types",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_car_body_types", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "regions_auto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_regions_auto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "auto_users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientId = table.Column<Guid>(type: "uuid", nullable: false),
                    ModelGenerationId = table.Column<Guid>(type: "uuid", nullable: false),
                    VIN = table.Column<string>(type: "character varying(17)", maxLength: 17, nullable: false),
                    Color = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NumberAuto = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    CarBodyType = table.Column<int>(type: "integer", nullable: true),
                    Region = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auto_users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_auto_users_car_body_types_CarBodyType",
                        column: x => x.CarBodyType,
                        principalTable: "car_body_types",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_auto_users_clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_auto_users_models_generations_ModelGenerationId",
                        column: x => x.ModelGenerationId,
                        principalTable: "models_generations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_auto_users_regions_auto_Region",
                        column: x => x.Region,
                        principalTable: "regions_auto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "car_body_types",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 0, "Sedan" },
                    { 1, "Hatchback" },
                    { 2, "Liftback" },
                    { 3, "StationWagon" },
                    { 4, "Coupe" },
                    { 5, "Fastback" },
                    { 6, "Suv" },
                    { 7, "Minivan" },
                    { 8, "Limousine" },
                    { 9, "Convertible" },
                    { 10, "Roadster" },
                    { 11, "Targa" },
                    { 12, "Phaeton" },
                    { 13, "Pickup" },
                    { 14, "Van" }
                });

            migrationBuilder.InsertData(
                table: "regions_auto",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 0, "Unknown" },
                    { 1, "RussiaAndCIS" },
                    { 2, "Europe" },
                    { 3, "China" },
                    { 4, "SouthKorea" },
                    { 5, "MiddleEast" },
                    { 6, "Japan" },
                    { 7, "NorthAmerica" },
                    { 8, "AsiaGeneral" },
                    { 9, "LatinAmerica" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_auto_users_CarBodyType",
                table: "auto_users",
                column: "CarBodyType");

            migrationBuilder.CreateIndex(
                name: "IX_auto_users_ClientId",
                table: "auto_users",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_auto_users_ModelGenerationId",
                table: "auto_users",
                column: "ModelGenerationId");

            migrationBuilder.CreateIndex(
                name: "IX_auto_users_NumberAuto",
                table: "auto_users",
                column: "NumberAuto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_auto_users_Region",
                table: "auto_users",
                column: "Region");

            migrationBuilder.CreateIndex(
                name: "IX_auto_users_VIN_ClientId",
                table: "auto_users",
                columns: new[] { "VIN", "ClientId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auto_users");

            migrationBuilder.DropTable(
                name: "car_body_types");

            migrationBuilder.DropTable(
                name: "regions_auto");
        }
    }
}
