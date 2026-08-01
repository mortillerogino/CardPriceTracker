using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardPriceTracker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCardExternalPriceId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExternalPriceId",
                table: "Cards",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExternalPriceId",
                table: "Cards");
        }
    }
}
