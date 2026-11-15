using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantPosSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryItemNavProp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InventoryItemId",
                table: "MenuItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InventoryItemId1",
                table: "MenuItems",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 1,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 2,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 3,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 4,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 5,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 6,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 7,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 8,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 9,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 10,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 11,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 12,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 13,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 14,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 15,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 16,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 17,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 18,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 19,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 20,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 21,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 22,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 23,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 24,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 25,
                columns: new[] { "InventoryItemId", "InventoryItemId1" },
                values: new object[] { 0, null });

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_InventoryItemId1",
                table: "MenuItems",
                column: "InventoryItemId1");

            migrationBuilder.AddForeignKey(
                name: "FK_MenuItems_InventoryItems_InventoryItemId1",
                table: "MenuItems",
                column: "InventoryItemId1",
                principalTable: "InventoryItems",
                principalColumn: "InventoryItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MenuItems_InventoryItems_InventoryItemId1",
                table: "MenuItems");

            migrationBuilder.DropIndex(
                name: "IX_MenuItems_InventoryItemId1",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "InventoryItemId",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "InventoryItemId1",
                table: "MenuItems");
        }
    }
}
