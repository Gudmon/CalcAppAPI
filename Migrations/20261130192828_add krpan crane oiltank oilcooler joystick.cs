using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalcAppAPI.Migrations
{
    /// <inheritdoc />
    public partial class addkrpancraneoiltankoilcoolerjoystick : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KrpanCraneKrpanCraneSupportLegs_KrpanCraneSupportLeg_KrpanCraneSupportLegsId",
                table: "KrpanCraneKrpanCraneSupportLegs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KrpanCraneSupportLeg",
                table: "KrpanCraneSupportLeg");

            migrationBuilder.RenameTable(
                name: "KrpanCraneSupportLeg",
                newName: "KrpanCraneSupportLegs");

            migrationBuilder.AddColumn<int>(
                name: "KrpanCraneOilCoolerId",
                table: "KrpanCrane",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "KrpanCraneOilTankId",
                table: "KrpanCrane",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_KrpanCraneSupportLegs",
                table: "KrpanCraneSupportLegs",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "KrpanCraneJoysticks",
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
                    table.PrimaryKey("PK_KrpanCraneJoysticks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCraneOilCooler",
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
                    table.PrimaryKey("PK_KrpanCraneOilCooler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCraneOilTanks",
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
                    table.PrimaryKey("PK_KrpanCraneOilTanks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCraneKrpanCraneJoysticks",
                columns: table => new
                {
                    KrpanCraneJoysticksId = table.Column<int>(type: "int", nullable: false),
                    KrpanCranesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCraneKrpanCraneJoysticks", x => new { x.KrpanCraneJoysticksId, x.KrpanCranesId });
                    table.ForeignKey(
                        name: "FK_KrpanCraneKrpanCraneJoysticks_KrpanCraneJoysticks_KrpanCraneJoysticksId",
                        column: x => x.KrpanCraneJoysticksId,
                        principalTable: "KrpanCraneJoysticks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KrpanCraneKrpanCraneJoysticks_KrpanCrane_KrpanCranesId",
                        column: x => x.KrpanCranesId,
                        principalTable: "KrpanCrane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { 2, null });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { 2, null });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { 2, null });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { 2, null });

            migrationBuilder.UpdateData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "KrpanCraneOilCoolerId", "KrpanCraneOilTankId" },
                values: new object[] { 1, 1 });

            migrationBuilder.InsertData(
                table: "KrpanCraneJoysticks",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "", "", "Rádiós távirányító előkészítés", "418,33" },
                    { 2, "", "proporcionális funkcióval (8 csatorna), csak elektromos vezérléssel", "Rádiós távirányító HBC Spectrum 1", "2988,91" },
                    { 3, "", "csak LX6 szelepek választása esetén", "Rádiós távirányító HBC Spectrum 1 - joystickok nélkül", "1870,48" }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneOilCooler",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "", "", "Olajhűtő", "0" },
                    { 2, "", "", "Olajhűtő", "694,17" }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneOilTanks",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[] { 1, "", "", "100 l-es olajtartály", "0" });

            migrationBuilder.InsertData(
                table: "KrpanCraneKrpanCraneJoysticks",
                columns: new[] { "KrpanCraneJoysticksId", "KrpanCranesId" },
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
                    { 2, 13 },
                    { 3, 2 },
                    { 3, 4 },
                    { 3, 5 },
                    { 3, 6 },
                    { 3, 9 },
                    { 3, 10 },
                    { 3, 11 },
                    { 3, 12 },
                    { 3, 13 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCrane_KrpanCraneOilCoolerId",
                table: "KrpanCrane",
                column: "KrpanCraneOilCoolerId");

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCrane_KrpanCraneOilTankId",
                table: "KrpanCrane",
                column: "KrpanCraneOilTankId");

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCraneKrpanCraneJoysticks_KrpanCranesId",
                table: "KrpanCraneKrpanCraneJoysticks",
                column: "KrpanCranesId");

            migrationBuilder.AddForeignKey(
                name: "FK_KrpanCrane_KrpanCraneOilCooler_KrpanCraneOilCoolerId",
                table: "KrpanCrane",
                column: "KrpanCraneOilCoolerId",
                principalTable: "KrpanCraneOilCooler",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_KrpanCrane_KrpanCraneOilTanks_KrpanCraneOilTankId",
                table: "KrpanCrane",
                column: "KrpanCraneOilTankId",
                principalTable: "KrpanCraneOilTanks",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_KrpanCraneKrpanCraneSupportLegs_KrpanCraneSupportLegs_KrpanCraneSupportLegsId",
                table: "KrpanCraneKrpanCraneSupportLegs",
                column: "KrpanCraneSupportLegsId",
                principalTable: "KrpanCraneSupportLegs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KrpanCrane_KrpanCraneOilCooler_KrpanCraneOilCoolerId",
                table: "KrpanCrane");

            migrationBuilder.DropForeignKey(
                name: "FK_KrpanCrane_KrpanCraneOilTanks_KrpanCraneOilTankId",
                table: "KrpanCrane");

            migrationBuilder.DropForeignKey(
                name: "FK_KrpanCraneKrpanCraneSupportLegs_KrpanCraneSupportLegs_KrpanCraneSupportLegsId",
                table: "KrpanCraneKrpanCraneSupportLegs");

            migrationBuilder.DropTable(
                name: "KrpanCraneKrpanCraneJoysticks");

            migrationBuilder.DropTable(
                name: "KrpanCraneOilCooler");

            migrationBuilder.DropTable(
                name: "KrpanCraneOilTanks");

            migrationBuilder.DropTable(
                name: "KrpanCraneJoysticks");

            migrationBuilder.DropIndex(
                name: "IX_KrpanCrane_KrpanCraneOilCoolerId",
                table: "KrpanCrane");

            migrationBuilder.DropIndex(
                name: "IX_KrpanCrane_KrpanCraneOilTankId",
                table: "KrpanCrane");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KrpanCraneSupportLegs",
                table: "KrpanCraneSupportLegs");

            migrationBuilder.DropColumn(
                name: "KrpanCraneOilCoolerId",
                table: "KrpanCrane");

            migrationBuilder.DropColumn(
                name: "KrpanCraneOilTankId",
                table: "KrpanCrane");

            migrationBuilder.RenameTable(
                name: "KrpanCraneSupportLegs",
                newName: "KrpanCraneSupportLeg");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KrpanCraneSupportLeg",
                table: "KrpanCraneSupportLeg",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_KrpanCraneKrpanCraneSupportLegs_KrpanCraneSupportLeg_KrpanCraneSupportLegsId",
                table: "KrpanCraneKrpanCraneSupportLegs",
                column: "KrpanCraneSupportLegsId",
                principalTable: "KrpanCraneSupportLeg",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
