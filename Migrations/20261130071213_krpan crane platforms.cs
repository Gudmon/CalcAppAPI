using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalcAppAPI.Migrations
{
    /// <inheritdoc />
    public partial class krpancraneplatforms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KrpanCranePlatform",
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
                    table.PrimaryKey("PK_KrpanCranePlatform", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCranePlatforms",
                columns: table => new
                {
                    KrpanCranePlatformsId = table.Column<int>(type: "int", nullable: false),
                    KrpanCranesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCranePlatforms", x => new { x.KrpanCranePlatformsId, x.KrpanCranesId });
                    table.ForeignKey(
                        name: "FK_KrpanCranePlatforms_KrpanCranePlatform_KrpanCranePlatformsId",
                        column: x => x.KrpanCranePlatformsId,
                        principalTable: "KrpanCranePlatform",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KrpanCranePlatforms_KrpanCrane_KrpanCranesId",
                        column: x => x.KrpanCranesId,
                        principalTable: "KrpanCrane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "KrpanCranePlatform",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "", "", "Állóplatform", "578,00" },
                    { 2, "", "", "Állóplatform két létrával", "798,83" },
                    { 3, "", "", "Állóplatform", "0" },
                    { 4, "", "", "Állóplatform két létrával", "220,83" },
                    { 5, "", "", "Állóplatform nélkül", "-289,00" }
                });

            migrationBuilder.InsertData(
                table: "KrpanCranePlatforms",
                columns: new[] { "KrpanCranePlatformsId", "KrpanCranesId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 3 },
                    { 1, 7 },
                    { 1, 8 },
                    { 2, 1 },
                    { 2, 3 },
                    { 2, 7 },
                    { 2, 8 },
                    { 3, 2 },
                    { 3, 4 },
                    { 3, 5 },
                    { 3, 6 },
                    { 3, 9 },
                    { 3, 10 },
                    { 3, 11 },
                    { 3, 12 },
                    { 3, 13 },
                    { 4, 2 },
                    { 4, 4 },
                    { 4, 5 },
                    { 4, 6 },
                    { 4, 9 },
                    { 4, 10 },
                    { 4, 11 },
                    { 4, 12 },
                    { 4, 13 },
                    { 5, 2 },
                    { 5, 4 },
                    { 5, 5 },
                    { 5, 6 },
                    { 5, 9 },
                    { 5, 10 },
                    { 5, 11 },
                    { 5, 12 },
                    { 5, 13 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCranePlatforms_KrpanCranesId",
                table: "KrpanCranePlatforms",
                column: "KrpanCranesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KrpanCranePlatforms");

            migrationBuilder.DropTable(
                name: "KrpanCranePlatform");
        }
    }
}
