using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductService.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "CreatedDate", "Description", "IsActive", "Name", "Price", "Quantity" },
                values: new object[,]
                {
                    { 1, "Electronics", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "High performance laptop for work and gaming", true, "Laptop", 75000m, 10 },
                    { 2, "Accessories", new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ergonomic wireless mouse with USB receiver", true, "Wireless Mouse", 1200m, 50 },
                    { 3, "Accessories", new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mechanical keyboard with RGB lighting", true, "Mechanical Keyboard", 3500m, 25 },
                    { 4, "Electronics", new DateTime(2026, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "27-inch Full HD IPS monitor", true, "Monitor", 15000m, 15 },
                    { 5, "Audio", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wireless over-ear headphones with noise cancellation", false, "Headphones", 5000m, 30 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
