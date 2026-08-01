using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardPriceTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCardPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Cards",
                type: "numeric(10,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "Cards");
        }
    }
}
