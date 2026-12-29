using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Thumbnail = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Product",
                columns: new[] { "Id", "Category", "Description", "Price", "Stock", "Thumbnail", "Title" },
                values: new object[,]
                {
                    { 1, "beauty", "The Essence Mascara Lash Princess is a popular mascara known for its volumizing and lengthening effects.", 9.99m, 99, "https://dummyjson.com", "Essence Mascara Lash Princess" },
                    { 2, "beauty", "The Eyeshadow Palette with Mirror offers a versatile range of eyeshadow shades for creating stunning eye looks.", 19.99m, 34, "https://dummyjson.com", "Eyeshadow Palette with Mirror" },
                    { 3, "beauty", "The Powder Canister is a finely milled setting powder designed to set makeup and control shine.", 14.99m, 89, "https://dummyjson.com", "Powder Canister" },
                    { 4, "fragrances", "CK One by Calvin Klein is a classic unisex fragrance, known for its fresh and clean scent.", 49.99m, 29, "https://dummyjson.com", "Calvin Klein CK One" },
                    { 5, "fragrances", "Coco Noir by Chanel is an elegant and mysterious fragrance, featuring notes of grapefruit, rose, and sandalwood.", 129.99m, 58, "https://dummyjson.com", "Chanel Coco Noir Eau De" },
                    { 6, "fragrances", "J'adore by Dior is a luxurious and floral fragrance, known for its blend of ylang-ylang, rose, and jasmine.", 89.99m, 98, "https://dummyjson.com", "Dior J'adore" },
                    { 7, "furniture", "The Annibale Colombo Bed is a luxurious and elegant bed frame, crafted with high-quality materials.", 1899.99m, 88, "https://dummyjson.com", "Annibale Colombo Bed" },
                    { 8, "furniture", "The Knoll Saarinen Executive Conference Chair is a modern and ergonomic chair.", 499.99m, 26, "https://dummyjson.com", "Knoll Saarinen Executive Conference Chair" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Product");
        }
    }
}
