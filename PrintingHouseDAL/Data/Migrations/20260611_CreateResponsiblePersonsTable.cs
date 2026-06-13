using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrintingHouseDAL.Data.Migrations
{
    public partial class CreateResponsiblePersonsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) create new ResponsiblePersons table
            migrationBuilder.CreateTable(
                name: "ResponsiblePersons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VendorId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResponsiblePersons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResponsiblePersons_Vendors_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Vendors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ResponsiblePersons_VendorId",
                table: "ResponsiblePersons",
                column: "VendorId");

            // 2) move existing data from VendorPhones.name/description into ResponsiblePersons
            // Only move rows where name or description are not empty
            migrationBuilder.Sql(@"
                INSERT INTO ResponsiblePersons (name, description, PhoneNumber, VendorId, CreatedAt, UpdatedAt)
                SELECT name, description, PhoneNumber, VendorId, CreatedAt, UpdatedAt
                FROM VendorPhones
                WHERE (name IS NOT NULL AND name <> '') OR (description IS NOT NULL AND description <> '');
            ");

            // 3) drop default constraints (if any) then drop the columns from VendorPhones
            migrationBuilder.Sql(@"
                -- drop default constraint for 'name' column if exists
                DECLARE @dfName sysname;
                SELECT @dfName = dc.name
                FROM sys.default_constraints dc
                JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
                JOIN sys.tables t ON t.object_id = c.object_id
                WHERE t.name = 'VendorPhones' AND c.name = 'name';
                IF @dfName IS NOT NULL
                BEGIN
                    EXEC('ALTER TABLE [dbo].[VendorPhones] DROP CONSTRAINT [' + @dfName + ']');
                END

                -- drop default constraint for 'description' column if exists
                DECLARE @dfDesc sysname;
                SELECT @dfDesc = dc.name
                FROM sys.default_constraints dc
                JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
                JOIN sys.tables t ON t.object_id = c.object_id
                WHERE t.name = 'VendorPhones' AND c.name = 'description';
                IF @dfDesc IS NOT NULL
                BEGIN
                    EXEC('ALTER TABLE [dbo].[VendorPhones] DROP CONSTRAINT [' + @dfDesc + ']');
                END

                IF COL_LENGTH('VendorPhones', 'name') IS NOT NULL
                    ALTER TABLE VendorPhones DROP COLUMN [name];
                IF COL_LENGTH('VendorPhones', 'description') IS NOT NULL
                    ALTER TABLE VendorPhones DROP COLUMN [description];
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Add columns back to VendorPhones
            migrationBuilder.Sql(@"
                IF COL_LENGTH('VendorPhones','name') IS NULL
                    ALTER TABLE VendorPhones ADD [name] nvarchar(max) NOT NULL DEFAULT N'';
                IF COL_LENGTH('VendorPhones','description') IS NULL
                    ALTER TABLE VendorPhones ADD [description] nvarchar(max) NOT NULL DEFAULT N'';
            ");

            // Move data back from ResponsiblePersons into VendorPhones.name/description where phone matches
            // This attempts to restore but may not be perfect if multiple responsible persons share phone numbers.
            migrationBuilder.Sql(@"
                UPDATE vp
                SET vp.name = rp.name,
                    vp.description = rp.description
                FROM VendorPhones vp
                INNER JOIN ResponsiblePersons rp ON vp.PhoneNumber = rp.PhoneNumber AND vp.VendorId = rp.VendorId;
            ");

            // Drop ResponsiblePersons table
            migrationBuilder.DropTable(
                name: "ResponsiblePersons");
        }
    }
}
