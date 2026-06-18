using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintingHouseDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkOrderToPurchaseInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WorkOrderId",
                table: "PurchaseInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseInvoices_WorkOrderId",
                table: "PurchaseInvoices",
                column: "WorkOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseInvoices_WorkOrders_WorkOrderId",
                table: "PurchaseInvoices",
                column: "WorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseInvoices_WorkOrders_WorkOrderId",
                table: "PurchaseInvoices");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseInvoices_WorkOrderId",
                table: "PurchaseInvoices");

            migrationBuilder.DropColumn(
                name: "WorkOrderId",
                table: "PurchaseInvoices");
        }
    }
}
