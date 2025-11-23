using netcore_blazor_e_commerce.Models;

namespace netcore_blazor_e_commerce.Services;

public class ProductService
{
    private readonly List<Category> _categories;
    private readonly List<Product> _products;

    public ProductService()
    {
        // Initialize categories
        _categories = new List<Category>
        {
            new Category { Id = 1, Name = "Electronics", Description = "Electronic devices and gadgets" },
            new Category { Id = 2, Name = "Clothing", Description = "Fashion and apparel" },
            new Category { Id = 3, Name = "Books", Description = "Books and literature" },
            new Category { Id = 4, Name = "Home & Garden", Description = "Home improvement and garden supplies" }
        };

        // Initialize products
        _products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop Pro 15", Description = "High-performance laptop with 16GB RAM", Price = 1299.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Laptop", CategoryId = 1, StockQuantity = 15 },
            new Product { Id = 2, Name = "Wireless Mouse", Description = "Ergonomic wireless mouse", Price = 29.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Mouse", CategoryId = 1, StockQuantity = 50 },
            new Product { Id = 3, Name = "Smartphone X", Description = "Latest smartphone with 5G support", Price = 899.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Phone", CategoryId = 1, StockQuantity = 25 },
            new Product { Id = 4, Name = "Cotton T-Shirt", Description = "Comfortable cotton t-shirt", Price = 19.99m, ImageUrl = "https://via.placeholder.com/300x200?text=T-Shirt", CategoryId = 2, StockQuantity = 100 },
            new Product { Id = 5, Name = "Denim Jeans", Description = "Classic blue denim jeans", Price = 49.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Jeans", CategoryId = 2, StockQuantity = 75 },
            new Product { Id = 6, Name = "Winter Jacket", Description = "Warm winter jacket", Price = 89.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Jacket", CategoryId = 2, StockQuantity = 30 },
            new Product { Id = 7, Name = "Programming Guide", Description = "Complete guide to modern programming", Price = 39.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Book", CategoryId = 3, StockQuantity = 40 },
            new Product { Id = 8, Name = "Mystery Novel", Description = "Bestselling mystery thriller", Price = 14.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Novel", CategoryId = 3, StockQuantity = 60 },
            new Product { Id = 9, Name = "Garden Tool Set", Description = "Complete garden tool set", Price = 59.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Tools", CategoryId = 4, StockQuantity = 20 },
            new Product { Id = 10, Name = "LED Desk Lamp", Description = "Adjustable LED desk lamp", Price = 34.99m, ImageUrl = "https://via.placeholder.com/300x200?text=Lamp", CategoryId = 4, StockQuantity = 45 }
        };

        // Link products to categories
        foreach (var product in _products)
        {
            product.Category = _categories.FirstOrDefault(c => c.Id == product.CategoryId);
        }
    }

    public Task<List<Product>> GetAllProductsAsync()
    {
        return Task.FromResult(_products.ToList());
    }

    public Task<Product?> GetProductByIdAsync(int id)
    {
        return Task.FromResult(_products.FirstOrDefault(p => p.Id == id));
    }

    public Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        return Task.FromResult(_products.Where(p => p.CategoryId == categoryId).ToList());
    }

    public Task<List<Category>> GetAllCategoriesAsync()
    {
        return Task.FromResult(_categories.ToList());
    }

    public Task<Category?> GetCategoryByIdAsync(int id)
    {
        return Task.FromResult(_categories.FirstOrDefault(c => c.Id == id));
    }
}
