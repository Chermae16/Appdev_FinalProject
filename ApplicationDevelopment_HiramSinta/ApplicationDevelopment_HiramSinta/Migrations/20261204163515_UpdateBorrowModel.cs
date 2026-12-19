using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplicationDevelopment_HiramSinta.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBorrowModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "Borrows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Borrows",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RequestedAt",
                table: "Borrows",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ServiceId",
                table: "Borrows",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Borrows_ItemId",
                table: "Borrows",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Borrows_ServiceId",
                table: "Borrows",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Borrows_Item_ItemId",
                table: "Borrows",
                column: "ItemId",
                principalTable: "Item",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Borrows_Services_ServiceId",
                table: "Borrows",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "ServiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Borrows_Item_ItemId",
                table: "Borrows");

            migrationBuilder.DropForeignKey(
                name: "FK_Borrows_Services_ServiceId",
                table: "Borrows");

            migrationBuilder.DropIndex(
                name: "IX_Borrows_ItemId",
                table: "Borrows");

            migrationBuilder.DropIndex(
                name: "IX_Borrows_ServiceId",
                table: "Borrows");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "Borrows");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Borrows");

            migrationBuilder.DropColumn(
                name: "RequestedAt",
                table: "Borrows");

            migrationBuilder.DropColumn(
                name: "ServiceId",
                table: "Borrows");
        }
    }
}
