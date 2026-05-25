using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingForm.Migrations
{
    /// <inheritdoc />
    public partial class BookingForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Coupons_CouponId",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Products_CityId",
                table: "Categories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Products",
                table: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.RenameTable(
                name: "Products",
                newName: "Cities");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "Reservations");

            migrationBuilder.RenameIndex(
                name: "IX_Categories_CouponId",
                table: "Reservations",
                newName: "IX_Reservations_CouponId");

            migrationBuilder.RenameIndex(
                name: "IX_Categories_CityId",
                table: "Reservations",
                newName: "IX_Reservations_CityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cities",
                table: "Cities",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reservations",
                table: "Reservations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Cities_CityId",
                table: "Reservations",
                column: "CityId",
                principalTable: "Cities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Coupons_CouponId",
                table: "Reservations",
                column: "CouponId",
                principalTable: "Coupons",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Cities_CityId",
                table: "Reservations");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Coupons_CouponId",
                table: "Reservations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reservations",
                table: "Reservations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cities",
                table: "Cities");

            migrationBuilder.RenameTable(
                name: "Reservations",
                newName: "Categories");

            migrationBuilder.RenameTable(
                name: "Cities",
                newName: "Products");

            migrationBuilder.RenameIndex(
                name: "IX_Reservations_CouponId",
                table: "Categories",
                newName: "IX_Categories_CouponId");

            migrationBuilder.RenameIndex(
                name: "IX_Reservations_CityId",
                table: "Categories",
                newName: "IX_Categories_CityId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Products",
                table: "Products",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Coupons_CouponId",
                table: "Categories",
                column: "CouponId",
                principalTable: "Coupons",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Products_CityId",
                table: "Categories",
                column: "CityId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
