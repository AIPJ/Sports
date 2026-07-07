using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsCommunity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CashfreePaymentGateway : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Gateway",
                table: "payments",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentSessionId",
                table: "payments",
                type: "TEXT",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gateway",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "PaymentSessionId",
                table: "payments");
        }
    }
}
