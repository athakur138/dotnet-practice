using Ecommerce.Api.DTOs;

namespace Ecommerce.Api.Interfaces
{
    public interface IInventoryService
    {
        Task<List<InventoryDto>> GetAllAsync();
        Task<InventoryDto?> GetByProductIdAsync(int productId);
        Task<(bool IsSuccess, string? Error, InventoryDto? Data)> CreateAsync(CreateInventoryDto input);
        Task<(bool IsSuccess, string? Error)> UpdateStockAsync(int productId, UpdateInventoryStockDto input);
        Task<(bool IsSuccess, string? Error)> DeleteByProductIdAsync(int productId);
    }
}
