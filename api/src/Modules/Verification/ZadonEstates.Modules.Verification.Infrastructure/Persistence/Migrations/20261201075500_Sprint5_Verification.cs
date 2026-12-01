using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZadonEstates.Modules.Verification.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Sprint5_Verification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "verification");

            migrationBuilder.CreateTable(
                name: "kyc_records",
                schema: "verification",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    city_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    digilocker_reference_encrypted = table.Column<string>(type: "text", nullable: true),
                    aadhaar_last_four = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    pan_encrypted = table.Column<string>(type: "text", nullable: true),
                    pan_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    rera_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    rera_verified = table.Column<bool>(type: "boolean", nullable: false),
                    aadhaar_doc_key = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    pan_doc_key = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    review_note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    reviewed_by_admin_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reviewed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kyc_records", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_kyc_records_user_id",
                schema: "verification",
                table: "kyc_records",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_kyc_records_pan_hash",
                schema: "verification",
                table: "kyc_records",
                column: "pan_hash");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "kyc_records",
                schema: "verification");
        }
    }
}
