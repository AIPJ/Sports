using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsCommunity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MemberProfileCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "member_profiles",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "member_profiles",
                type: "REAL",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "member_profiles");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "member_profiles");
        }
    }
}
