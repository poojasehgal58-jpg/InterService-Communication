using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventoryService.Migrations
{
    /// <inheritdoc />
    public partial class InventoryService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Plants",
                columns: table => new
                {
                    Pid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plants", x => x.Pid);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Cid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Cid);
                    table.ForeignKey(
                        name: "FK_Categories_Plants_Pid",
                        column: x => x.Pid,
                        principalTable: "Plants",
                        principalColumn: "Pid");
                });

            migrationBuilder.CreateTable(
                name: "Toys",
                columns: table => new
                {
                    Tid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    PricePerUnit = table.Column<double>(type: "float", nullable: true),
                    Cid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Toys", x => x.Tid);
                    table.ForeignKey(
                        name: "FK_Toys_Categories_Cid",
                        column: x => x.Cid,
                        principalTable: "Categories",
                        principalColumn: "Cid");
                });

            migrationBuilder.InsertData(
                table: "Plants",
                columns: new[] { "Pid", "Location" },
                values: new object[,]
                {
                    { 1, "Hyderabad" },
                    { 2, "Bangalore" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Cid", "CName", "Pid" },
                values: new object[,]
                {
                    { 1, "Soft Toys", 1 },
                    { 2, "Educational", 1 },
                    { 3, "Outdoor", 2 }
                });

            migrationBuilder.InsertData(
                table: "Toys",
                columns: new[] { "Tid", "Cid", "PricePerUnit", "Quantity", "TName" },
                values: new object[,]
                {
                    { 1, 1, 299.99000000000001, 100, "Teddy Bear" },
                    { 2, 2, 199.5, 150, "Puzzle" },
                    { 3, 3, 149.0, 80, "Frisbee" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Pid",
                table: "Categories",
                column: "Pid");

            migrationBuilder.CreateIndex(
                name: "IX_Toys_Cid",
                table: "Toys",
                column: "Cid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Toys");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Plants");
        }
    }
}
