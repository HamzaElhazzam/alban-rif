using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlbanStore.Data.Migrations;

/// <inheritdoc />
public partial class _20261222223122_HeroSlides : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "HeroSlides",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Subtitle = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ButtonText = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                LinkUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ImageAsBackground = table.Column<bool>(type: "bit", nullable: false),
                Theme = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HeroSlides", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "HeroSlides");
    }
}
