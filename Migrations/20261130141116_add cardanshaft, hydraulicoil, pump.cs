using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalcAppAPI.Migrations
{
    /// <inheritdoc />
    public partial class addcardanshafthydraulicoilpump : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KrpanTrailer_KrpanCardanShaft_KrpanCardanShaftId",
                table: "KrpanTrailer");

            migrationBuilder.DropTable(
                name: "KrpanCardanShaft");

            migrationBuilder.DropIndex(
                name: "IX_KrpanTrailer_KrpanCardanShaftId",
                table: "KrpanTrailer");

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 10, 4 });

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

            migrationBuilder.DropColumn(
                name: "KrpanCardanShaftId",
                table: "KrpanTrailer");

            migrationBuilder.CreateTable(
                name: "KrpanCraneCardanShafts",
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
                    table.PrimaryKey("PK_KrpanCraneCardanShafts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCraneHydraulicOils",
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
                    table.PrimaryKey("PK_KrpanCraneHydraulicOils", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCranePumps",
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
                    table.PrimaryKey("PK_KrpanCranePumps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCranesCardanShafts",
                columns: table => new
                {
                    KrpanCraneCardanShaftsId = table.Column<int>(type: "int", nullable: false),
                    KrpanCranesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCranesCardanShafts", x => new { x.KrpanCraneCardanShaftsId, x.KrpanCranesId });
                    table.ForeignKey(
                        name: "FK_KrpanCranesCardanShafts_KrpanCraneCardanShafts_KrpanCraneCardanShaftsId",
                        column: x => x.KrpanCraneCardanShaftsId,
                        principalTable: "KrpanCraneCardanShafts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KrpanCranesCardanShafts_KrpanCrane_KrpanCranesId",
                        column: x => x.KrpanCranesId,
                        principalTable: "KrpanCrane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCraneKrpanCraneHydraulicOils",
                columns: table => new
                {
                    KrpanCraneHydraulicOilsId = table.Column<int>(type: "int", nullable: false),
                    KrpanCranesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCraneKrpanCraneHydraulicOils", x => new { x.KrpanCraneHydraulicOilsId, x.KrpanCranesId });
                    table.ForeignKey(
                        name: "FK_KrpanCraneKrpanCraneHydraulicOils_KrpanCraneHydraulicOils_KrpanCraneHydraulicOilsId",
                        column: x => x.KrpanCraneHydraulicOilsId,
                        principalTable: "KrpanCraneHydraulicOils",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KrpanCraneKrpanCraneHydraulicOils_KrpanCrane_KrpanCranesId",
                        column: x => x.KrpanCranesId,
                        principalTable: "KrpanCrane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KrpanCranesPumps",
                columns: table => new
                {
                    KrpanCranePumpsId = table.Column<int>(type: "int", nullable: false),
                    KrpanCranesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCranesPumps", x => new { x.KrpanCranePumpsId, x.KrpanCranesId });
                    table.ForeignKey(
                        name: "FK_KrpanCranesPumps_KrpanCranePumps_KrpanCranePumpsId",
                        column: x => x.KrpanCranePumpsId,
                        principalTable: "KrpanCranePumps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KrpanCranesPumps_KrpanCrane_KrpanCranesId",
                        column: x => x.KrpanCranesId,
                        principalTable: "KrpanCrane",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneCardanShafts",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "", "ajánlott opció, egyoldali nagy szögű", "Kardántengely Walterscheid WWE 2480-SDF25-910", "435,00" },
                    { 2, "", "", "Kardántengely Walterscheid W2300", "199,17" }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneHydraulicOils",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "", "csak önálló hidraulikarendszerrel", "BIO hidraulikaolaj", "497,00" },
                    { 2, "", "csak önálló hidraulikarendszerrel", "BIO hidraulikaolaj", "568,00" },
                    { 3, "", "csak önálló hidraulikarendszerrel", "Hidraulikaolaj VG 46", "0" },
                    { 4, "", "csak önálló hidraulikarendszerrel", "BIO hidraulikaolaj", "711,23" },
                    { 5, "", "alacsony nyomású vezérléssel", "HVLP 32", "104,76" }
                });

            migrationBuilder.InsertData(
                table: "KrpanCranePumps",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, "", "BASIC", "Önálló hidraulikarendszer öntöttvas szivattyúval (1 funkció)", "1411,20" },
                    { 2, "", "BASIC", "Önálló hidraulikarendszer öntöttvas szivattyúval (1 funkció)", "1703,33" },
                    { 3, "", "PROFI 1", "LX6 + öntöttvas szivattyú (max 3 funkció)", "1703,33" },
                    { 4, "", "PROFI+", "LX6 (LS) + traktor hidraulikus LS-rendszer (max 6 funkció)", "366,84" },
                    { 5, "", "PROFI 2", "LX6 + tandem öntöttvas szivattyú (max 4 funkció)", "2203,00" },
                    { 6, "", "PROFI 1", "LX6 + öntöttvas szivattyú (max 3 funkció)", "0" },
                    { 7, "", "BASIC", "Dugattyús szivattyú multiplikátorral (1 funkció)", "1268,33" },
                    { 8, "", "SEMI PROFI", "Tandem öntöttvas szivattyú (max 2 funkció - kétkörös szeleppel)", "500,00" },
                    { 9, "", "SEMI PROFI", "Kétáramú dugattyús szivattyú multiplikátorral (max 2 funkció - kétkörös szeleppel)", "2750,83" },
                    { 10, "", "PROFI 1", "LX6 + kétáramú dugattyús szivattyú multiplikátorral (max 3 funkció)", "768,33" },
                    { 11, "", "PROFI 2", "LX6 + tandem öntöttvas szivattyú (max 4 funkció)", "500,00" },
                    { 12, "", "PROFI 2", "LX6 + kétáramú dugattyús szivattyú multiplikátorral (max 4 funkció)", "2750,83" },
                    { 13, "", "PROFI+", "LX6 (LS) + LS változó dugattyús szivattyú multiplikátorral (max 6 funkció)", "4361,67" },
                    { 14, "", "PROFI+", "LX6 (LS) + traktor hidraulikus LS-rendszer (max 6 funkció)", "0" }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneRotator",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[] { 12, "", "", "Indexator GV45 +", "0" });

            migrationBuilder.UpdateData(
                table: "KrpanCraneShockAbsorber",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Szimpla lengéscsillapító");

            migrationBuilder.UpdateData(
                table: "KrpanCraneShockAbsorber",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Dupla lengéscsillapító");

            migrationBuilder.InsertData(
                table: "KrpanGrapple",
                columns: new[] { "Id", "Code", "Description", "Name", "Price" },
                values: new object[] { 8, "", "", "Körbála adapter GR-hez", "480,83" });

            migrationBuilder.InsertData(
                table: "KrpanCraneKrpanCraneHydraulicOils",
                columns: new[] { "KrpanCraneHydraulicOilsId", "KrpanCranesId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 3 },
                    { 1, 7 },
                    { 1, 8 },
                    { 1, 10 },
                    { 1, 12 },
                    { 2, 9 },
                    { 2, 11 },
                    { 3, 9 },
                    { 3, 11 },
                    { 4, 2 },
                    { 4, 4 },
                    { 4, 5 },
                    { 4, 6 },
                    { 4, 13 },
                    { 5, 2 },
                    { 5, 4 },
                    { 5, 5 },
                    { 5, 6 },
                    { 5, 13 }
                });

            migrationBuilder.InsertData(
                table: "KrpanCraneRotators",
                columns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                values: new object[] { 12, 4 });

            migrationBuilder.InsertData(
                table: "KrpanCranesCardanShafts",
                columns: new[] { "KrpanCraneCardanShaftsId", "KrpanCranesId" },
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
                    { 2, 3 },
                    { 2, 7 },
                    { 2, 8 },
                    { 2, 9 },
                    { 2, 10 },
                    { 2, 11 },
                    { 2, 12 }
                });

            migrationBuilder.InsertData(
                table: "KrpanCranesPumps",
                columns: new[] { "KrpanCranePumpsId", "KrpanCranesId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 3 },
                    { 1, 7 },
                    { 1, 8 },
                    { 2, 9 },
                    { 2, 10 },
                    { 2, 11 },
                    { 2, 12 },
                    { 3, 9 },
                    { 3, 10 },
                    { 3, 11 },
                    { 3, 12 },
                    { 4, 9 },
                    { 4, 10 },
                    { 4, 11 },
                    { 4, 12 },
                    { 5, 10 },
                    { 5, 12 },
                    { 6, 2 },
                    { 6, 4 },
                    { 6, 5 },
                    { 6, 6 },
                    { 6, 13 },
                    { 7, 2 },
                    { 7, 4 },
                    { 7, 5 },
                    { 7, 6 },
                    { 7, 13 },
                    { 8, 2 },
                    { 8, 4 },
                    { 8, 5 },
                    { 8, 6 },
                    { 8, 13 },
                    { 9, 2 },
                    { 9, 4 },
                    { 9, 5 },
                    { 9, 6 },
                    { 9, 13 },
                    { 10, 2 },
                    { 10, 4 },
                    { 10, 5 },
                    { 10, 6 },
                    { 10, 13 },
                    { 11, 2 },
                    { 11, 4 },
                    { 11, 5 },
                    { 11, 6 },
                    { 11, 13 },
                    { 12, 2 },
                    { 12, 4 },
                    { 12, 5 },
                    { 12, 6 },
                    { 12, 13 },
                    { 13, 2 },
                    { 13, 4 },
                    { 13, 5 },
                    { 13, 6 },
                    { 13, 13 },
                    { 14, 2 },
                    { 14, 4 },
                    { 14, 5 },
                    { 14, 6 },
                    { 14, 13 }
                });

            migrationBuilder.InsertData(
                table: "KrpanGrapplesCrane",
                columns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                values: new object[,]
                {
                    { 2, 8 },
                    { 4, 8 },
                    { 5, 8 },
                    { 6, 8 },
                    { 9, 8 },
                    { 10, 8 },
                    { 11, 8 },
                    { 12, 8 },
                    { 13, 8 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCraneKrpanCraneHydraulicOils_KrpanCranesId",
                table: "KrpanCraneKrpanCraneHydraulicOils",
                column: "KrpanCranesId");

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCranesCardanShafts_KrpanCranesId",
                table: "KrpanCranesCardanShafts",
                column: "KrpanCranesId");

            migrationBuilder.CreateIndex(
                name: "IX_KrpanCranesPumps_KrpanCranesId",
                table: "KrpanCranesPumps",
                column: "KrpanCranesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KrpanCraneKrpanCraneHydraulicOils");

            migrationBuilder.DropTable(
                name: "KrpanCranesCardanShafts");

            migrationBuilder.DropTable(
                name: "KrpanCranesPumps");

            migrationBuilder.DropTable(
                name: "KrpanCraneHydraulicOils");

            migrationBuilder.DropTable(
                name: "KrpanCraneCardanShafts");

            migrationBuilder.DropTable(
                name: "KrpanCranePumps");

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotators",
                keyColumns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                keyValues: new object[] { 12, 4 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 2, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 4, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 5, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 6, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 9, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 10, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 11, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 12, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanGrapplesCrane",
                keyColumns: new[] { "KrpanCranesId", "KrpanGrapplesId" },
                keyValues: new object[] { 13, 8 });

            migrationBuilder.DeleteData(
                table: "KrpanCraneRotator",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "KrpanGrapple",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.AddColumn<int>(
                name: "KrpanCardanShaftId",
                table: "KrpanTrailer",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "KrpanCardanShaft",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KrpanCardanShaft", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "KrpanCardanShaft",
                columns: new[] { "Id", "Code", "Name", "Price" },
                values: new object[] { 1, "200004712", "Kardántengely Walterscheid WWE 2480-SDF25-910 (egyik oldalon nagy hajlásszögű)", "540" });

            migrationBuilder.InsertData(
                table: "KrpanCraneRotators",
                columns: new[] { "KrpanCraneRotatorsId", "KrpanCranesId" },
                values: new object[,]
                {
                    { 10, 4 },
                    { 11, 5 },
                    { 11, 6 },
                    { 11, 13 }
                });

            migrationBuilder.UpdateData(
                table: "KrpanCraneShockAbsorber",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Szimpla");

            migrationBuilder.UpdateData(
                table: "KrpanCraneShockAbsorber",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Dupla");

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 1,
                column: "KrpanCardanShaftId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 2,
                column: "KrpanCardanShaftId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 3,
                column: "KrpanCardanShaftId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 4,
                column: "KrpanCardanShaftId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 5,
                column: "KrpanCardanShaftId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 6,
                column: "KrpanCardanShaftId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 7,
                column: "KrpanCardanShaftId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 8,
                column: "KrpanCardanShaftId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 9,
                column: "KrpanCardanShaftId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 10,
                column: "KrpanCardanShaftId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 11,
                column: "KrpanCardanShaftId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 12,
                column: "KrpanCardanShaftId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 13,
                column: "KrpanCardanShaftId",
                value: null);

            migrationBuilder.UpdateData(
                table: "KrpanTrailer",
                keyColumn: "Id",
                keyValue: 14,
                column: "KrpanCardanShaftId",
                value: 1);

            migrationBuilder.CreateIndex(
                name: "IX_KrpanTrailer_KrpanCardanShaftId",
                table: "KrpanTrailer",
                column: "KrpanCardanShaftId");

            migrationBuilder.AddForeignKey(
                name: "FK_KrpanTrailer_KrpanCardanShaft_KrpanCardanShaftId",
                table: "KrpanTrailer",
                column: "KrpanCardanShaftId",
                principalTable: "KrpanCardanShaft",
                principalColumn: "Id");
        }
    }
}
