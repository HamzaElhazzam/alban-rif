using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlbanStore.Data.Migrations;

/// <inheritdoc />
public partial class _20261212175424_ManagerGovernoratesAndGuestOrders : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "UserId",
            table: "Orders",
            type: "nvarchar(450)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(450)");

        migrationBuilder.AddColumn<string>(
            name: "PublicToken",
            table: "Orders",
            type: "nvarchar(40)",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        // Existing orders need a unique token before the unique index is created.
        migrationBuilder.Sql("UPDATE Orders SET PublicToken = LOWER(REPLACE(CONVERT(nvarchar(36), NEWID()), '-', ''))");

        migrationBuilder.CreateTable(
            name: "ManagerGovernorates",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Governorate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ManagerGovernorates", x => new { x.UserId, x.Governorate });
                table.ForeignKey(
                    name: "FK_ManagerGovernorates_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Keep each manager's existing single governorate as their first assignment.
        migrationBuilder.Sql(@"INSERT INTO ManagerGovernorates (UserId, Governorate)
            SELECT Id, ManagedGovernorate FROM AspNetUsers
            WHERE ManagedGovernorate IS NOT NULL AND ManagedGovernorate <> ''");

        migrationBuilder.DropColumn(
            name: "ManagedGovernorate",
            table: "AspNetUsers");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CreatedAt",
            table: "Orders",
            column: "CreatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_PublicToken",
            table: "Orders",
            column: "PublicToken",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ManagedGovernorate",
            table: "AspNetUsers",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true);

        // Keep one governorate per manager when going back.
        migrationBuilder.Sql(@"UPDATE u SET ManagedGovernorate = (SELECT TOP 1 Governorate FROM ManagerGovernorates m WHERE m.UserId = u.Id)
            FROM AspNetUsers u");

        migrationBuilder.DropTable(
            name: "ManagerGovernorates");

        migrationBuilder.DropIndex(
            name: "IX_Orders_CreatedAt",
            table: "Orders");

        migrationBuilder.DropIndex(
            name: "IX_Orders_PublicToken",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "PublicToken",
            table: "Orders");

        // Guest orders have no account, which the old schema cannot represent.
        migrationBuilder.Sql("DELETE FROM OrderItems WHERE OrderId IN (SELECT Id FROM Orders WHERE UserId IS NULL)");
        migrationBuilder.Sql("DELETE FROM Orders WHERE UserId IS NULL");

        migrationBuilder.AlterColumn<string>(
            name: "UserId",
            table: "Orders",
            type: "nvarchar(450)",
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(450)",
            oldNullable: true);
    }
}
