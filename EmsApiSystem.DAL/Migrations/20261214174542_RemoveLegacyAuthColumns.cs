using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmsApiSystem.DAL.Migrations
{
    public partial class RemoveLegacyAuthColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RefreshToken",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "RefreshTokenExpiryDate",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RefreshToken",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RefreshTokenExpiryDate",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            // Restore User Roles During Rollback
            migrationBuilder.Sql(@"
                UPDATE u
                SET u.[Role] = r.[Name]
                FROM [Users] u
                INNER JOIN [Roles] r
                    ON u.[RoleId] = r.[Id];
            ");
        }
    }
}