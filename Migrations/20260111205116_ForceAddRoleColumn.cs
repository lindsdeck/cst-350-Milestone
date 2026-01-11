using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Milestone.Migrations
{
    /// <inheritdoc />
    public partial class ForceAddRoleColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
        name: "Role",
        table: "Users",
        type: "nvarchar(max)",
        nullable: false,
        defaultValue: "Standard");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
        name: "Role",
        table: "Users");
        }
    }
}
