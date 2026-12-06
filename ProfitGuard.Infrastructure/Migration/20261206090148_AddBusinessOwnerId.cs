using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProfitGuard.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBusinessOwnerId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BusinessOwnerId",
                table: "Supplier",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessOwnerId",
                table: "Sale",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessOwnerId",
                table: "Purchase",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessOwnerId",
                table: "Product",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessOwnerId",
                table: "Expense",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessOwnerId",
                table: "Categories",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_BusinessOwnerId",
                table: "Supplier",
                column: "BusinessOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Sale_BusinessOwnerId",
                table: "Sale",
                column: "BusinessOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_BusinessOwnerId",
                table: "Purchase",
                column: "BusinessOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_BusinessOwnerId",
                table: "Product",
                column: "BusinessOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Expense_BusinessOwnerId",
                table: "Expense",
                column: "BusinessOwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_BusinessOwnerId",
                table: "Categories",
                column: "BusinessOwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_AspNetUsers_BusinessOwnerId",
                table: "Categories",
                column: "BusinessOwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Expense_AspNetUsers_BusinessOwnerId",
                table: "Expense",
                column: "BusinessOwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_AspNetUsers_BusinessOwnerId",
                table: "Product",
                column: "BusinessOwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchase_AspNetUsers_BusinessOwnerId",
                table: "Purchase",
                column: "BusinessOwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sale_AspNetUsers_BusinessOwnerId",
                table: "Sale",
                column: "BusinessOwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Supplier_AspNetUsers_BusinessOwnerId",
                table: "Supplier",
                column: "BusinessOwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_AspNetUsers_BusinessOwnerId",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_Expense_AspNetUsers_BusinessOwnerId",
                table: "Expense");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_AspNetUsers_BusinessOwnerId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_AspNetUsers_BusinessOwnerId",
                table: "Purchase");

            migrationBuilder.DropForeignKey(
                name: "FK_Sale_AspNetUsers_BusinessOwnerId",
                table: "Sale");

            migrationBuilder.DropForeignKey(
                name: "FK_Supplier_AspNetUsers_BusinessOwnerId",
                table: "Supplier");

            migrationBuilder.DropIndex(
                name: "IX_Supplier_BusinessOwnerId",
                table: "Supplier");

            migrationBuilder.DropIndex(
                name: "IX_Sale_BusinessOwnerId",
                table: "Sale");

            migrationBuilder.DropIndex(
                name: "IX_Purchase_BusinessOwnerId",
                table: "Purchase");

            migrationBuilder.DropIndex(
                name: "IX_Product_BusinessOwnerId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Expense_BusinessOwnerId",
                table: "Expense");

            migrationBuilder.DropIndex(
                name: "IX_Categories_BusinessOwnerId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "BusinessOwnerId",
                table: "Supplier");

            migrationBuilder.DropColumn(
                name: "BusinessOwnerId",
                table: "Sale");

            migrationBuilder.DropColumn(
                name: "BusinessOwnerId",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "BusinessOwnerId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "BusinessOwnerId",
                table: "Expense");

            migrationBuilder.DropColumn(
                name: "BusinessOwnerId",
                table: "Categories");
        }
    }
}
