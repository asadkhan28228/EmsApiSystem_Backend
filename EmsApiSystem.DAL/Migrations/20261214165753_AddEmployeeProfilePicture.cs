using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmsApiSystem.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeProfilePicture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeDocuments_EmployeeId",
                table: "EmployeeDocuments");

            migrationBuilder.AddColumn<bool>(
                name: "IsProfilePicture",
                table: "EmployeeDocuments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDocuments_Employee_ProfilePicture",
                table: "EmployeeDocuments",
                column: "EmployeeId",
                unique: true,
                filter: "[IsProfilePicture] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EmployeeDocuments_Employee_ProfilePicture",
                table: "EmployeeDocuments");

            migrationBuilder.DropColumn(
                name: "IsProfilePicture",
                table: "EmployeeDocuments");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDocuments_EmployeeId",
                table: "EmployeeDocuments",
                column: "EmployeeId");
        }
    }
}
