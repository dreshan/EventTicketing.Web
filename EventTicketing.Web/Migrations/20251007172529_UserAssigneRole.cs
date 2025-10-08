using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventTicketing.Web.Migrations
{
    /// <inheritdoc />
    public partial class UserAssigneRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserRoleId",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserRoleId",
                table: "Users");
        }
    }
}
