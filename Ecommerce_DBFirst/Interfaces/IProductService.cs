using Ecommerce_DBFirst.Models;

namespace Ecommerce_DBFirst.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsAsync(int? categoryId, string? searchTerm, string? sortOrder);
        Task<List<Category>> GetCategoriesAsync();
        Task<List<Category>> GetCategoriesForDropdownAsync();
        Task<Product?> GetProductWithCategoryByIdAsync(int id);
        Task<Product?> GetProductByIdAsync(int id);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(Product product);
        Task<List<Product>> GetProductsByCategoryAsync(int categoryId);
    }
}
