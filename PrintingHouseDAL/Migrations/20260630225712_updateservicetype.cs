using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintingHouseDAL.Migrations
{
    /// <inheritdoc />
    public partial class updateservicetype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ServiceTypeId",
                table: "PurchaseInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoices_ServiceTypeId",
                table: "PurchaseInvoices",
                column: "ServiceTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoices_ServiceTypes_ServiceTypeId",
                table: "PurchaseInvoices",
                column: "ServiceTypeId",
                principalTable: "ServiceTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoices_ServiceTypes_ServiceTypeId",
                table: "PurchaseInvoices");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseInvoices_ServiceTypeId",
                table: "PurchaseInvoices");

            migrationBuilder.DropColumn(
                name: "ServiceTypeId",
                table: "PurchaseInvoices");
        }
    }
}
