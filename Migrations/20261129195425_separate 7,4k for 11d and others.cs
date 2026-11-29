using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalcAppAPI.Migrations
{
    /// <inheritdoc />
    public partial class separate74kfor11dandothers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneTrailer",
                keyColumns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                keyValues: new object[] { 2, 4 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneTrailer",
                keyColumns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneTrailer",
                keyColumns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                keyValues: new object[] { 2, 7 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneTrailer",
                keyColumns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                keyValues: new object[] { 2, 8 });

            migrationBuilder.CreateTable(
                name: "KrpanCraneShockAbsorber",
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
                    table.PrimaryKey("PK_KrpanCraneShockAbsorber", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCraneShockAbsorbers",
                columns: table => new
                {
                    KrpanCraneShockAbsorbersId = table.Column<int>(type: "int", nullable: false),
                    KrpanCranesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCraneShockAbsorbers", x => new { x.KrpanCraneShockAbsorbersId, x.KrpanCranesId });
                    table.ForeignKey(
                        name: "FK_KrpanCraneShockAbsorbers_KrpanCraneShockAbsorber_KrpanCraneShockAbsorbersId",
                        column: x => x.KrpanCraneShockAbsorbersId,
                        principalTable: "KrpanCraneShockAbsorber",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KrpanCraneShockAbsorbers_KrpanCrane_KrpanCranesId",
                        column: x => x.KrpanCranesId,
                        principalTable: "KrpanCrane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "KrpanCrane",
                columns: new[] { "Id", "BrutLiftingTorque", "Description", "KrpanCraneControlLeverProtectionId", "KrpanCraneSlewingDriveId", "KrpanCraneTractorHydraulicsId", "LiftCapacityAtFourMeters", "LiftCapacityAtMaxReach", "MaxReach", "MaxReachWithGrabOpen", "Name", "NetLiftingTorque", "OilQuantityInTank", "Price", "SlewCylinders", "SlewTorque", "SlewingAngle", "SystemPressure", "TelescopicStages", "Weight" },
                values: new object[] { 13, "80", "", 1, 1, 1, "1860", "850", "7.4", "8.0", "GD 7,4 K", "63", "100", "23994,17", "4", "22", "380", "230", "1", "1516" });

            migrationBuilder.InsertData(
                table: "KrpanCraneRotators",
                columns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                values: new object[,]
                {
                    { 10, 5 },
                    { 10, 6 },
                    { 11, 5 },
                    { 11, 6 }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneShockAbsorber",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "", "", "Szimpla", "257,50" },
                    { 2, "", "", "Dupla", "360,83" }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneControlsCrane",
                columns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                values: new object[,]
                {
                    { 11, 13 },
                    { 12, 13 },
                    { 13, 13 },
                    { 14, 13 },
                    { 15, 13 },
                    { 16, 13 },
                    { 17, 13 },
                    { 18, 13 },
                    { 19, 13 },
                    { 20, 13 }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneRotators",
                columns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                values: new object[,]
                {
                    { 6, 13 },
                    { 7, 13 },
                    { 8, 13 },
                    { 9, 13 },
                    { 10, 13 },
                    { 11, 13 }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneShockAbsorbers",
                columns: new[] { "KrpanCraneShockAbsorbersId", "KrpanCranesId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 1, 4 },
                    { 1, 5 },
                    { 1, 6 },
                    { 1, 7 },
                    { 1, 8 },
                    { 1, 9 },
                    { 1, 10 },
                    { 1, 11 },
                    { 1, 12 },
                    { 1, 13 },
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

            migrationBuilder.InsertData(
                table: "KrpanCraneTrailer",
                columns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                values: new object[,]
                {
                    { 13, 4 },
                    { 13, 5 },
                    { 13, 7 },
                    { 13, 8 }
                });

            migrationBuilder.InsertData(
                table: "KrpanGrapplesCrane",
                columns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                values: new object[,]
                {
                    { 13, 3 },
                    { 13, 4 },
                    { 13, 5 },
                    { 13, 6 },
                    { 13, 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCraneShockAbsorbers_KrpanCranesId",
                table: "KrpanCraneShockAbsorbers",
                column: "KrpanCranesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KrpanCraneShockAbsorbers");

            migrationBuilder.DropTable(
                name: "KrpanCraneShockAbsorber");

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 11, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 12, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 13, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 14, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 15, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 16, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 17, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 18, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 19, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneControlsCrane",
                keyColumns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                keyValues: new object[] { 20, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 6, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 7, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 8, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 9, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 10, 5 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 10, 6 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 10, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 11, 5 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 11, 6 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 11, 13 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneTrailer",
                keyColumns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                keyValues: new object[] { 13, 4 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneTrailer",
                keyColumns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                keyValues: new object[] { 13, 5 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneTrailer",
                keyColumns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                keyValues: new object[] { 13, 7 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneTrailer",
                keyColumns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                keyValues: new object[] { 13, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 13, 3 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 13, 4 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 13, 5 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 13, 6 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 13, 7 });

            migrationBuilder.DeleteData(
                table: "KrpanCrane",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.InsertData(
                table: "KrpanCraneControlsCrane",
                columns: new[] { "KrpanCraneControlsId", "KrpanCraneId" },
                values: new object[] { 1, 2 });

            migrationBuilder.InsertData(
                table: "KrpanCraneTrailer",
                columns: new[] { "KrpanCraneId", "KrpanTrailerId" },
                values: new object[,]
                {
                    { 2, 4 },
                    { 2, 5 },
                    { 2, 7 },
                    { 2, 8 }
                });
        }
    }
}
