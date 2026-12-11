using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlbanStore.Data.Migrations;

/// <inheritdoc />
public partial class _20261211182321_GovernoratesAndRemoveVerification : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "VerificationCodes");

        migrationBuilder.AddColumn<string>(
            name: "Governorate",
            table: "Orders",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "ManagedGovernorate",
            table: "AspNetUsers",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Orders_Governorate",
            table: "Orders",
            column: "Governorate");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Orders_Governorate",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "Governorate",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ManagedGovernorate",
            table: "AspNetUsers");

        migrationBuilder.CreateTable(
            name: "VerificationCodes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProductId = table.Column<int>(type: "int", nullable: true),
                CheckCount = table.Column<int>(type: "int", nullable: false),
                Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                FirstCheckedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VerificationCodes", x => x.Id);
                table.ForeignKey(
                    name: "FK_VerificationCodes_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_VerificationCodes_Code",
            table: "VerificationCodes",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_VerificationCodes_ProductId",
            table: "VerificationCodes",
            column: "ProductId");
    }
}
