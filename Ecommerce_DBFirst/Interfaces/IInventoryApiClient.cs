using Ecommerce_DBFirst.ViewModels;

namespace Ecommerce_DBFirst.Interfaces
{
    public interface IInventoryApiClient
    {
        Task<List<InventoryItemVM>> GetAllAsync();
        Task<InventoryItemVM?> GetByProductIdAsync(int productId);
        Task<(bool IsSuccess, string? Error)> CreateAsync(InventoryCreateVM input);
        Task<(bool IsSuccess, string? Error)> UpdateStockAsync(int productId, InventoryUpdateVM input);
        Task<(bool IsSuccess, string? Error)> DeleteAsync(int productId);
    }
}
