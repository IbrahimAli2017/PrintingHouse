using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintingHouseDAL.Migrations
{
    /// <inheritdoc />
    public partial class Init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clients_CommercialRegister",
                table: "Clients");

            migrationBuilder.AlterColumn<string>(
                name: "CommercialRegister",
                table: "Clients",
                type: "nchar(15)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nchar(15)");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_CommercialRegister",
                table: "Clients",
                column: "CommercialRegister",
                unique: true,
                filter: "[CommercialRegister] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clients_CommercialRegister",
                table: "Clients");

            migrationBuilder.AlterColumn<string>(
                name: "CommercialRegister",
                table: "Clients",
                type: "nchar(15)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nchar(15)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_CommercialRegister",
                table: "Clients",
                column: "CommercialRegister",
                unique: true);
        }
    }
}
