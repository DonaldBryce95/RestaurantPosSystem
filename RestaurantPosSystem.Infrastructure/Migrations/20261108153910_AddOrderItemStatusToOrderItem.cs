using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantPosSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderItemStatusToOrderItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderItemStatus",
                table: "OrderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderItemStatus",
                table: "OrderItems");
        }
    }
}
