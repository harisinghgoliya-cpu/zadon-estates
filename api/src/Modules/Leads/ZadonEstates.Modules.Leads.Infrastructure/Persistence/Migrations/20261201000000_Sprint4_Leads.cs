using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZadonEstates.Modules.Leads.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Sprint4_Leads : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(name: "leads");

            migrationBuilder.CreateTable(
                name: "leads",
                schema: "leads",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    listing_id = table.Column<Guid>(type: "uuid", nullable: false),
                    buyer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_id = table.Column<Guid>(type: "uuid", nullable: false),
                    agent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    city_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    buyer_message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    seller_note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    contacted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    qualified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    closed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_leads", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_leads_buyer_id",
                schema: "leads",
                table: "leads",
                column: "buyer_id");

            migrationBuilder.CreateIndex(
                name: "IX_leads_buyer_id_listing_id",
                schema: "leads",
                table: "leads",
                columns: ["buyer_id", "listing_id"]);

            migrationBuilder.CreateIndex(
                name: "IX_leads_city_id",
                schema: "leads",
                table: "leads",
                column: "city_id");

            migrationBuilder.CreateIndex(
                name: "IX_leads_listing_id",
                schema: "leads",
                table: "leads",
                column: "listing_id");

            migrationBuilder.CreateIndex(
                name: "IX_leads_status",
                schema: "leads",
                table: "leads",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "leads", schema: "leads");
        }
    }
}
