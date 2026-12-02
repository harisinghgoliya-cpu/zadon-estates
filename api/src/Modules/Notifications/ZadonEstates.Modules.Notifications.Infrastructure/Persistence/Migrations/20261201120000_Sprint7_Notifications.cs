using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ZadonEstates.Modules.Notifications.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Sprint7_Notifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "notifications");

            migrationBuilder.CreateTable(
                name: "notification_templates",
                schema: "notifications",
                columns: table => new
                {
                    key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    title_en = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    title_hi = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    body_en = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    body_hi = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    event_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    recipient = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notification_templates", x => x.key);
                });

            migrationBuilder.CreateTable(
                name: "in_app_notifications",
                schema: "notifications",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    city_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    template_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    body = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    is_read = table.Column<bool>(type: "boolean", nullable: false),
                    read_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_in_app_notifications", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_in_app_notifications_event_type",
                schema: "notifications",
                table: "in_app_notifications",
                column: "event_type");

            migrationBuilder.CreateIndex(
                name: "IX_in_app_notifications_expires_at",
                schema: "notifications",
                table: "in_app_notifications",
                column: "expires_at");

            migrationBuilder.CreateIndex(
                name: "IX_in_app_notifications_user_id",
                schema: "notifications",
                table: "in_app_notifications",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_in_app_notifications_user_id_is_read",
                schema: "notifications",
                table: "in_app_notifications",
                columns: new[] { "user_id", "is_read" });

            migrationBuilder.CreateIndex(
                name: "IX_notification_templates_event_type",
                schema: "notifications",
                table: "notification_templates",
                column: "event_type");

            // NTF-R03: seed default templates
            migrationBuilder.InsertData(
                schema: "notifications",
                table: "notification_templates",
                columns: new[] { "key", "event_type", "recipient", "title_en", "title_hi", "body_en", "body_hi" },
                values: new object[,]
                {
                    { "lead.created.owner", "lead.created", "owner", "New Enquiry", "नई जांच", "Someone is interested in your listing", "कोई आपकी लिस्टिंग में रुचि रखता है" },
                    { "lead.status_changed.buyer", "lead.status_changed", "buyer", "Enquiry Update", "जांच अपडेट", "Your enquiry status has been updated", "आपकी जांच की स्थिति अपडेट की गई है" },
                    { "listing.approved.lister", "listing.approved", "lister", "Listing Live!", "लिस्टिंग लाइव!", "Your property listing is now live", "आपकी प्रॉपर्टी लिस्टिंग अब लाइव है" },
                    { "listing.rejected.lister", "listing.rejected", "lister", "Listing Needs Changes", "लिस्टिंग में बदलाव चाहिए", "Your listing requires attention", "आपकी लिस्टिंग पर ध्यान देने की आवश्यकता है" },
                    { "kyc.approved.user", "kyc.approved", "user", "Identity Verified", "पहचान सत्यापित", "Your KYC verification is complete", "आपका KYC सत्यापन पूरा हो गया है" },
                    { "kyc.rejected.user", "kyc.rejected", "user", "KYC Needs Attention", "KYC में बदलाव चाहिए", "Please review your KYC submission", "कृपया अपनी KYC सबमिशन की समीक्षा करें" },
                    { "kyc.submitted.admin", "kyc.submitted", "admin", "New KYC Submission", "नई KYC सबमिशन", "A new KYC submission requires review", "एक नई KYC सबमिशन की समीक्षा की आवश्यकता है" },
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "in_app_notifications",
                schema: "notifications");

            migrationBuilder.DropTable(
                name: "notification_templates",
                schema: "notifications");
        }
    }
}
