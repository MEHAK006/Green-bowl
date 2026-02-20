using GreenBowlFoods.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public interface IRawMaterialInventoryRepository : IRepository<RawMaterialInventory>
    {
        Task<List<RawMaterialInventory>> GetAllAvailableWithDetailsAsync();
        Task<RawMaterialInventory?> GetFirstByMaterialIdWithDetailsAsync(int materialId);
        Task<List<RawMaterialInventory>> GetAvailableStockAsync(int materialId);
        Task<List<RawMaterialInventory>> GetAvailableStockFIFOAsync(int materialId);
        Task<List<RawMaterialInventory>> GetExpiringStockAsync(int days);
        Task<List<RawMaterialInventory>> GetLowStockItemsAsync();
        Task<List<RawMaterialInventory>> GetLowStockItemsAsync(decimal lowStockThreshold);
        Task UpdateQuantityAsync(int inventoryId, decimal usedQty);
        Task<decimal> GetTotalAvailableQuantityAsync(int materialId);
    }
}
