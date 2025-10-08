using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventTicketing.Web.Migrations
{
    /// <inheritdoc />
    public partial class UserIsAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAdminCreate",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAdminCreate",
                table: "Users");
        }
    }
}
