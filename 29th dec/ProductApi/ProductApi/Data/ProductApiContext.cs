using Microsoft.EntityFrameworkCore;
using ProductApi.Models;

public class ProductApiContext(DbContextOptions<ProductApiContext> options) : DbContext(options)
{
    public DbSet<ProductApi.Models.Product> Product { get; set; } = default!;
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Title = "Essence Mascara Lash Princess", Description = "The Essence Mascara Lash Princess is a popular mascara known for its volumizing and lengthening effects.", Category = "beauty", Price = 9.99m, Stock = 99, Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/essence-mascara-lash-princess/thumbnail.webp" },
            new Product { Id = 2, Title = "Eyeshadow Palette with Mirror", Description = "The Eyeshadow Palette with Mirror offers a versatile range of eyeshadow shades for creating stunning eye looks.", Category = "beauty", Price = 19.99m, Stock = 34, Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/eyeshadow-palette-with-mirror/thumbnail.webp" },
            new Product { Id = 3, Title = "Powder Canister", Description = "The Powder Canister is a finely milled setting powder designed to set makeup and control shine.", Category = "beauty", Price = 14.99m, Stock = 89, Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/powder-canister/thumbnail.webp" },
            new Product { Id = 4, Title = "Calvin Klein CK One", Description = "CK One by Calvin Klein is a classic unisex fragrance, known for its fresh and clean scent.", Category = "fragrances", Price = 49.99m, Stock = 29, Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/red-lipstick/thumbnail.webp" },
            new Product { Id = 5, Title = "Chanel Coco Noir Eau De", Description = "Coco Noir by Chanel is an elegant and mysterious fragrance, featuring notes of grapefruit, rose, and sandalwood.", Category = "fragrances", Price = 129.99m, Stock = 58, Thumbnail = "https://cdn.dummyjson.com/product-images/beauty/red-nail-polish/thumbnail.webp" },
            new Product { Id = 6, Title = "Dior J'adore", Description = "J'adore by Dior is a luxurious and floral fragrance, known for its blend of ylang-ylang, rose, and jasmine.", Category = "fragrances", Price = 89.99m, Stock = 98, Thumbnail = "https://cdn.dummyjson.com/product-images/fragrances/calvin-klein-ck-one/thumbnail.webp" },
            new Product { Id = 7, Title = "Annibale Colombo Bed", Description = "The Annibale Colombo Bed is a luxurious and elegant bed frame, crafted with high-quality materials.", Category = "furniture", Price = 1899.99m, Stock = 88, Thumbnail = "https://cdn.dummyjson.com/product-images/fragrances/chanel-coco-noir-eau-de/thumbnail.webp" },
            new Product { Id = 8, Title = "Knoll Saarinen Executive Conference Chair", Description = "The Knoll Saarinen Executive Conference Chair is a modern and ergonomic chair.", Category = "furniture", Price = 499.99m, Stock = 26, Thumbnail = "https://cdn.dummyjson.com/product-images/fragrances/dior-j'adore/thumbnail.webp" }
        );
    }
}
