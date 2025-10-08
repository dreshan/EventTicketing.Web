using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventTicketing.Web.Migrations
{
    /// <inheritdoc />
    public partial class ETicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ETickets_Event_EventId",
                table: "ETickets");

            migrationBuilder.DropIndex(
                name: "IX_ETickets_EventId",
                table: "ETickets");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ETickets_EventId",
                table: "ETickets",
                column: "EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_ETickets_Event_EventId",
                table: "ETickets",
                column: "EventId",
                principalTable: "Event",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
