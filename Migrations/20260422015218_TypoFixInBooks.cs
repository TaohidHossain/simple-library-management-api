using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace library_management_api.Migrations
{
    /// <inheritdoc />
    public partial class TypoFixInBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "availableCopies",
                table: "Books",
                newName: "AvailableCopies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AvailableCopies",
                table: "Books",
                newName: "availableCopies");
        }
    }
}
