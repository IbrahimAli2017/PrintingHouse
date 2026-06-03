using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintingHouseDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddNonClusteredIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Clients_CommercialRegister",
                table: "Clients",
                column: "CommercialRegister",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientPhones_PhoneNumber",
                table: "ClientPhones",
                column: "PhoneNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clients_CommercialRegister",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_ClientPhones_PhoneNumber",
                table: "ClientPhones");
        }
    }
}
