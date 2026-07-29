using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardPriceTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCardImageUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Cards",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Cards");
        }
    }
}
