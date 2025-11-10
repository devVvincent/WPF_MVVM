using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WpfApp3.Migrations
{
    /// <inheritdoc />
    public partial class updateModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Person_PersonId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_PersonId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "PersonId",
                table: "Product");

            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "Person",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Person_ProductId",
                table: "Person",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_Person_Product_ProductId",
                table: "Person",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Person_Product_ProductId",
                table: "Person");

            migrationBuilder.DropIndex(
                name: "IX_Person_ProductId",
                table: "Person");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "Person");

            migrationBuilder.AddColumn<int>(
                name: "PersonId",
                table: "Product",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_PersonId",
                table: "Product",
                column: "PersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Person_PersonId",
                table: "Product",
                column: "PersonId",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
