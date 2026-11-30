using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalcAppAPI.Migrations
{
    /// <inheritdoc />
    public partial class krpancranelights : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KrpanCraneLights",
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
                    table.PrimaryKey("PK_KrpanCraneLights", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCraneKrpanCraneLights",
                columns: table => new
                {
                    KrpanCraneLightsId = table.Column<int>(type: "int", nullable: false),
                    KrpanCranesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCraneKrpanCraneLights", x => new { x.KrpanCraneLightsId, x.KrpanCranesId });
                    table.ForeignKey(
                        name: "FK_KrpanCraneKrpanCraneLights_KrpanCraneLights_KrpanCraneLightsId",
                        column: x => x.KrpanCraneLightsId,
                        principalTable: "KrpanCraneLights",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KrpanCraneKrpanCraneLights_KrpanCrane_KrpanCranesId",
                        column: x => x.KrpanCranesId,
                        principalTable: "KrpanCrane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneLights",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "", "", "2x LED munkalámpa", "318,33" },
                    { 2, "", "", "4x LED munkalámpa", "520,00" }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneKrpanCraneLights",
                columns: new[] { "KrpanCraneLightsId", "KrpanCranesId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 3 },
                    { 1, 7 },
                    { 1, 8 },
                    { 1, 9 },
                    { 1, 10 },
                    { 1, 11 },
                    { 1, 12 },
                    { 2, 1 },
                    { 2, 2 },
                    { 2, 3 },
                    { 2, 4 },
                    { 2, 5 },
                    { 2, 6 },
                    { 2, 7 },
                    { 2, 8 },
                    { 2, 9 },
                    { 2, 10 },
                    { 2, 11 },
                    { 2, 12 },
                    { 2, 13 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCraneKrpanCraneLights_KrpanCranesId",
                table: "KrpanCraneKrpanCraneLights",
                column: "KrpanCranesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KrpanCraneKrpanCraneLights");

            migrationBuilder.DropTable(
                name: "KrpanCraneLights");
        }
    }
}
