using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booking.Logs.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingEventEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BookingEventEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    PropertyId = table.Column<int>(type: "int", nullable: false),
                    GuestId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HostId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OccurredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConsumedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RawPayload = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingEventEntries", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookingEventEntries_BookingId",
                table: "BookingEventEntries",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingEventEntries_EventId",
                table: "BookingEventEntries",
                column: "EventId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookingEventEntries_EventType",
                table: "BookingEventEntries",
                column: "EventType");

            migrationBuilder.CreateIndex(
                name: "IX_BookingEventEntries_OccurredAtUtc",
                table: "BookingEventEntries",
                column: "OccurredAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingEventEntries");
        }
    }
}
