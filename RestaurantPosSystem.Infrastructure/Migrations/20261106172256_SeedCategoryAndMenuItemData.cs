using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurantPosSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedCategoryAndMenuItemData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "MenuItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MenuItemName",
                table: "MenuItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "MenuItems",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Starters" },
                    { 2, "Mains" },
                    { 3, "Desserts" },
                    { 4, "Drinks" },
                    { 5, "Sides" }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "MenuItemId", "CategoryId", "Description", "MenuItemName", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, "Please Enquire For Today's Fresh Soup", "Soup Of The Day", 11.99m },
                    { 2, 1, "Delicious Fresh Chicken Tenders", "Crispy Chicken Tenders", 9.99m },
                    { 3, 1, "Delicious fresh Mac & Cheese Square", "Mac & Cheese Square", 9.99m },
                    { 4, 1, "Delicious Hummus Served With Fresh Bread", "Hummus", 8.99m },
                    { 5, 1, "Fresh Cheese Selection", "Mixed Cheese Board", 12.99m },
                    { 6, 2, "Delicious Burger Served With Fries", "Traditional Burger & Fries", 22.99m },
                    { 7, 2, "T-Bone Steak, Served With Fries & Salad", "T-Bone Steak", 32.99m },
                    { 8, 2, "RibEye Steak, Served With Fries & Salad", "RibEye Steak", 30.99m },
                    { 9, 2, "Fresh Spaghetti Bolognese", "Spaghetti Bolognese", 18.99m },
                    { 10, 2, "Fresh Lasagne, Served With Garlic Bread", "Lasagne", 19.99m },
                    { 11, 3, "Choose Your Flavours: Strawberry, Chocolate, Vanilla and Mint Choc-Chip", "Three Scoop Ice Cream", 3.99m },
                    { 12, 3, "Petit Gateau, Served With Vanilla Ice Cream", "Petit Gateau", 6.99m },
                    { 13, 3, "Fresh Caramel Cheesecake, Served With Ice Cream Or Fresh Cream", "Caramel Cheesecake", 7.99m },
                    { 14, 3, "Choose Your Flavours: Strawberry, Chocolate, Vanilla and Mint Choc-Chip", "Ice Cream Sundae", 11.99m },
                    { 15, 3, "Fresh Pudin, Served With Ice Cream Or Fresh Cream", "Pudin", 5.99m },
                    { 16, 4, "Bottled Spring Water", "Spring Water", 1.99m },
                    { 17, 4, "Bottled Sparkling Water", "Sparkling Water", 1.99m },
                    { 18, 4, "Brahma Lager, 500ml", "Brahma Lager", 2.99m },
                    { 19, 4, "Original Lager, 500ml", "Original Lager", 2.99m },
                    { 20, 4, "Choice Of: Coca-Cola, Coca-Cola Zero, Guarana, Guarana Zero Sprite, Sprite Zero Fanta, Fanta Zero ", "Soda", 1.09m },
                    { 21, 5, "Delicious Fresh Halloumi Fries", "Halloumi Fries", 11.99m },
                    { 22, 5, "Delicious Fresh Garlic Bread", "Garlic Bread", 9.99m },
                    { 23, 5, "Delicious French Fries", "French Fries", 4.99m },
                    { 24, 5, "Delicious Fresh Corn On The Cob, Served With Butter", "Corn On The Cob", 3.99m },
                    { 25, 5, "Delicious Fresh Coleslaw", "Coleslaw", 2.99m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "MenuItemId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "Description",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "MenuItemName",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "Categories");
        }
    }
}
