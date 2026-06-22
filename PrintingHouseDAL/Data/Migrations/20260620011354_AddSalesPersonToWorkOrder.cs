using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintingHouseDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesPersonToWorkOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SalesPersonId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_SalesPersonId",
                table: "WorkOrders",
                column: "SalesPersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_SalesPersons_SalesPersonId",
                table: "WorkOrders",
                column: "SalesPersonId",
                principalTable: "SalesPersons",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_SalesPersons_SalesPersonId",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_SalesPersonId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "SalesPersonId",
                table: "WorkOrders");
        }
    }
}
