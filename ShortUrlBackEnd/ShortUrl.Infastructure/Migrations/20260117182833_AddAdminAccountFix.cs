using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShortUrl.Infastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminAccountFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Name", "PasswordHash", "Role" },
                values: new object[] { 1, "admin", "AQAAAAIAAYagAAAAEKlPCQpX676XxO+JbK+sp+bDvYbIbIVKuDP+4yN4CUlgrIGhM7x4YOr5ZWzanYDNZA==", 1 });
        }
    }
}
