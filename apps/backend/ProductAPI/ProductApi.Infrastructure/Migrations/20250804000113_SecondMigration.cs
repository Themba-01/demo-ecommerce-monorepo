using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SecondMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "idx_products_name",
                table: "Products",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "idx_products_price",
                table: "Products",
                column: "Price");

            migrationBuilder.CreateIndex(
                name: "idx_version",
                table: "Products",
                column: "Version");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_products_name",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "idx_products_price",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "idx_version",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "Products");
        }
    }
}
