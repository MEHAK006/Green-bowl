using GreenBowlFoods.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public interface IFinishedGoodsInventoryRepository : IRepository<FinishedGoodsInventory>
    {
        Task<List<FinishedGoodsInventory>> GetAvailableStockAsync(int productId);
        Task<List<FinishedGoodsInventory>> GetAvailableStockFIFOAsync(int productId);
        Task DeductQuantityAsync(int inventoryId, decimal quantity);
        Task<decimal> GetTotalAvailableQuantityAsync(int productId);
    }
}
