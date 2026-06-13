using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintingHouseDAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class MakeCommercialRegisterNullable_Update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // drop columns only if they exist to avoid update failure on databases already migrated
            migrationBuilder.Sql(@"
                IF COL_LENGTH('VendorPhones','description') IS NOT NULL
                    ALTER TABLE VendorPhones DROP COLUMN [description];
                IF COL_LENGTH('VendorPhones','name') IS NOT NULL
                    ALTER TABLE VendorPhones DROP COLUMN [name];
            ");

            migrationBuilder.AlterColumn<string>(
                name: "CommercialRegister",
                table: "Vendors",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            // ResponsiblePersons table already created in earlier migration; skip creating it to avoid conflicts.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResponsiblePersons");

            migrationBuilder.AlterColumn<string>(
                name: "CommercialRegister",
                table: "Vendors",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "VendorPhones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "VendorPhones",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
