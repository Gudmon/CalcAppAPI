using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalcAppAPI.Migrations
{
    /// <inheritdoc />
    public partial class addkrpancranesupportlegs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 6, 4 });

            migrationBuilder.CreateTable(
                name: "KrpanCraneSupportLeg",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCraneSupportLeg", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCraneKrpanCraneSupportLegs",
                columns: table => new
                {
                    KrpanCraneSupportLegsId = table.Column<int>(type: "int", nullable: false),
                    KrpanCranesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCraneKrpanCraneSupportLegs", x => new { x.KrpanCraneSupportLegsId, x.KrpanCranesId });
                    table.ForeignKey(
                        name: "FK_KrpanCraneKrpanCraneSupportLegs_KrpanCraneSupportLeg_KrpanCraneSupportLegsId",
                        column: x => x.KrpanCraneSupportLegsId,
                        principalTable: "KrpanCraneSupportLeg",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KrpanCraneKrpanCraneSupportLegs_KrpanCrane_KrpanCranesId",
                        column: x => x.KrpanCranesId,
                        principalTable: "KrpanCrane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneSupportLeg",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "", "", "Lehajtható támasztólábak", "0" },
                    { 2, "", "", "A-támasztók", "255,00" }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneKrpanCraneSupportLegs",
                columns: new[] { "KrpanCraneSupportLegsId", "KrpanCranesId" },
                values: new object[,]
                {
                    { 1, 2 },
                    { 1, 4 },
                    { 1, 5 },
                    { 1, 6 },
                    { 1, 9 },
                    { 1, 10 },
                    { 1, 11 },
                    { 1, 12 },
                    { 1, 13 },
                    { 2, 2 },
                    { 2, 4 },
                    { 2, 5 },
                    { 2, 6 },
                    { 2, 9 },
                    { 2, 10 },
                    { 2, 11 },
                    { 2, 12 },
                    { 2, 13 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCraneKrpanCraneSupportLegs_KrpanCranesId",
                table: "KrpanCraneKrpanCraneSupportLegs",
                column: "KrpanCranesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KrpanCraneKrpanCraneSupportLegs");

            migrationBuilder.DropTable(
                name: "KrpanCraneSupportLeg");

            migrationBuilder.InsertData(
                table: "KrpanCraneRotators",
                columns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                values: new object[] { 6, 4 });
        }
    }
}
