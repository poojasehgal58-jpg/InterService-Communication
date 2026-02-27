using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderingService.Migrations
{
    /// <inheritdoc />
    public partial class OrderingService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactInformation = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "ShipToAddresses",
                columns: table => new
                {
                    Aid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipToAddresses", x => x.Aid);
                    table.ForeignKey(
                        name: "FK_ShipToAddresses_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Aid = table.Column<int>(type: "int", nullable: true),
                    Tid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_ShipToAddresses_Aid",
                        column: x => x.Aid,
                        principalTable: "ShipToAddresses",
                        principalColumn: "Aid");
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "ContactInformation", "Name" },
                values: new object[,]
                {
                    { 1, "ali@example.com", "Ali" },
                    { 2, "sara@example.com", "Sara" },
                    { 3, "john@example.com", "John" },
                    { 4, "ayesha@example.com", "Ayesha" },
                    { 5, "david@example.com", "David" }
                });

            migrationBuilder.InsertData(
                table: "ShipToAddresses",
                columns: new[] { "Aid", "Address", "CustomerId" },
                values: new object[,]
                {
                    { 1, "Hyderabad - A", 1 },
                    { 2, "Hyderabad - B", 1 },
                    { 3, "Mumbai - A", 2 },
                    { 4, "Mumbai - B", 2 },
                    { 5, "Delhi - A", 3 },
                    { 6, "Delhi - B", 3 },
                    { 7, "Chennai - A", 4 },
                    { 8, "Chennai - B", 4 },
                    { 9, "Bangalore - A", 5 },
                    { 10, "Bangalore - B", 5 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "Aid", "Tid" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 1 },
                    { 3, 2, 1 },
                    { 4, 2, 1 },
                    { 5, 3, 1 },
                    { 6, 3, 1 },
                    { 7, 4, 1 },
                    { 8, 4, 1 },
                    { 9, 5, 1 },
                    { 10, 5, 2 },
                    { 11, 6, 2 },
                    { 12, 6, 2 },
                    { 13, 7, 2 },
                    { 14, 7, 2 },
                    { 15, 8, 3 },
                    { 16, 8, 3 },
                    { 17, 9, 3 },
                    { 18, 9, 3 },
                    { 19, 10, 1 },
                    { 20, 10, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Aid",
                table: "Orders",
                column: "Aid");

            migrationBuilder.CreateIndex(
                name: "IX_ShipToAddresses_CustomerId",
                table: "ShipToAddresses",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "ShipToAddresses");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
