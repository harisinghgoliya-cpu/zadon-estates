using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZadonEstates.Modules.Listings.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Sprint9_ListingCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                schema: "listings",
                table: "listings",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                schema: "listings",
                table: "listings",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                schema: "listings",
                table: "listings");

            migrationBuilder.DropColumn(
                name: "Longitude",
                schema: "listings",
                table: "listings");
        }
    }
}
