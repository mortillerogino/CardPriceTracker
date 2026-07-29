using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardPriceTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCardQuantity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Cards",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Cards");
        }
    }
}
