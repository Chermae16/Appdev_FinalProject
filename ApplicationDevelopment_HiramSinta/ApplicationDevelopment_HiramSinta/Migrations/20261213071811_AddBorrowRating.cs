using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplicationDevelopment_HiramSinta.Migrations
{
    /// <inheritdoc />
    public partial class AddBorrowRating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BorrowerRating",
                table: "Borrows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OwnerRating",
                table: "Borrows",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BorrowerRating",
                table: "Borrows");

            migrationBuilder.DropColumn(
                name: "OwnerRating",
                table: "Borrows");
        }
    }
}
