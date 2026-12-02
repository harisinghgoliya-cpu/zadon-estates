using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZadonEstates.Modules.Admin.Infrastructure.Persistence.Migrations;

/// <summary>
/// Sprint 8 Admin migration: creates admin.cities and admin.localities tables.
/// Seeds Sikar city (UUID 00000000-0000-0000-0000-000000000001) and 10 key localities.
/// Fixed UUIDs resolve ZE-002: locality references in listings can be validated.
/// ADM-R05, ADM-R06, SRC-R09.
/// </summary>
public partial class Sprint8Admin : Migration
{
    // Fixed city UUID for Sikar — resolves ZE-002
    private static readonly Guid SikarCityId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "admin");

        migrationBuilder.CreateTable(
            name: "cities",
            schema: "admin",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                name_hi = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                state = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                latitude = table.Column<double>(type: "double precision", nullable: false),
                longitude = table.Column<double>(type: "double precision", nullable: false),
                pin_code_prefix = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                row_version = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_by = table.Column<Guid>(type: "uuid", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_cities", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "localities",
            schema: "admin",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                city_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                name_hi = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                latitude = table.Column<double>(type: "double precision", nullable: false),
                longitude = table.Column<double>(type: "double precision", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                row_version = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_by = table.Column<Guid>(type: "uuid", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_localities", x => x.id);
                table.ForeignKey(
                    name: "FK_localities_cities_city_id",
                    column: x => x.city_id,
                    principalSchema: "admin",
                    principalTable: "cities",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_cities_name",
            schema: "admin",
            table: "cities",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_localities_city_id_name",
            schema: "admin",
            table: "localities",
            columns: ["city_id", "name"],
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_localities_city_id",
            schema: "admin",
            table: "localities",
            column: "city_id");

        // ----------------------------------------------------------------
        // Seed Sikar city — fixed UUID resolves ZE-002
        // ----------------------------------------------------------------
        var seedTime = new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

        migrationBuilder.InsertData(
            schema: "admin",
            table: "cities",
            columns: ["id", "name", "name_hi", "state", "is_active", "latitude", "longitude",
                       "pin_code_prefix", "created_at", "updated_at", "is_deleted"],
            values: (object[])[SikarCityId, "Sikar", "सीकर", "Rajasthan", true, 27.6094, 75.1399, "332", seedTime, seedTime, false]);

        // ----------------------------------------------------------------
        // Seed 10 key Sikar localities — fixed UUIDs for ZE-002 resolution
        // ----------------------------------------------------------------
        (Guid Id, string Name, string NameHi, double Lat, double Lng)[] localities =
        [
            (Guid.Parse("00000000-0000-0000-0001-000000000001"), "Nehru Bazar",    "नेहरू बाज़ार",  27.6120, 75.1380),
            (Guid.Parse("00000000-0000-0000-0001-000000000002"), "Fatehpur Road",  "फतेहपुर रोड",   27.6050, 75.1550),
            (Guid.Parse("00000000-0000-0000-0001-000000000003"), "Piprali Road",   "पिपराली रोड",   27.6200, 75.1500),
            (Guid.Parse("00000000-0000-0000-0001-000000000004"), "Bajaj Colony",   "बजाज कॉलोनी",  27.6090, 75.1410),
            (Guid.Parse("00000000-0000-0000-0001-000000000005"), "Shyam Nagar",    "श्याम नगर",     27.6080, 75.1420),
            (Guid.Parse("00000000-0000-0000-0001-000000000006"), "Sanjay Colony",  "संजय कॉलोनी",  27.6070, 75.1430),
            (Guid.Parse("00000000-0000-0000-0001-000000000007"), "Old Bus Stand",  "पुराना बस स्टैंड", 27.6085, 75.1400),
            (Guid.Parse("00000000-0000-0000-0001-000000000008"), "Station Road",   "स्टेशन रोड",   27.6050, 75.1360),
            (Guid.Parse("00000000-0000-0000-0001-000000000009"), "Civil Lines",    "सिविल लाइन्स", 27.6100, 75.1399),
            (Guid.Parse("00000000-0000-0000-0001-000000000010"), "Ramgarh Road",   "रामगढ़ रोड",   27.6150, 75.1480),
        ];

        foreach (var (id, name, nameHi, lat, lng) in localities)
        {
            migrationBuilder.InsertData(
                schema: "admin",
                table: "localities",
                columns: ["id", "city_id", "name", "name_hi", "is_active", "latitude", "longitude",
                           "created_at", "updated_at", "is_deleted"],
                values: (object[])[id, SikarCityId, name, nameHi, true, lat, lng, seedTime, seedTime, false]);
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "localities", schema: "admin");
        migrationBuilder.DropTable(name: "cities", schema: "admin");
    }
}
