using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportsCommunity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EventBatchVersionConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "event_batches",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Version",
                table: "event_batches");
        }
    }
}
