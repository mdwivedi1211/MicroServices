using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderService.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CustomerEmail", "CustomerName", "IsActive", "OrderDate", "OrderStatus", "ProductId", "Quantity", "TotalAmount" },
                values: new object[,]
                {
                    { 1, "rahul@gmail.com", "Rahul Sharma", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 1, 2, 150000m },
                    { 2, "amit@gmail.com", "Amit Verma", true, new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pending", 2, 3, 3600m },
                    { 3, "priya@gmail.com", "Priya Singh", true, new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Processing", 3, 1, 3500m },
                    { 4, "vikas@gmail.com", "Vikas Gupta", false, new DateTime(2026, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cancelled", 4, 2, 30000m },
                    { 5, "neha@gmail.com", "Neha Patel", true, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pending", 5, 2, 10000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}
