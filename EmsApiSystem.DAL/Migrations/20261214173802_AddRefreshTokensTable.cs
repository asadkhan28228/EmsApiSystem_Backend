using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmsApiSystem.DAL.Migrations
{
    public partial class AddRefreshTokensTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    Token = table.Column<string>(
                        type: "nvarchar(128)",
                        maxLength: 128,
                        nullable: false),

                    ExpiryDate = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    IsRevoked = table.Column<bool>(
                        type: "bit",
                        nullable: false),

                    CreatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    UserId = table.Column<int>(
                        type: "int",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_RefreshTokens",
                        x => x.Id);

                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_Token",
                table: "RefreshTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            // Invalidate Old Refresh Tokens

            migrationBuilder.Sql(@"
                UPDATE [Users]
                SET [RefreshToken] = NULL,
                    [RefreshTokenExpiryDate] = NULL;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RefreshTokens");
        }
    }
}