using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Data;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public class FinishedGoodsInventoryRepository : Repository<FinishedGoodsInventory>, IFinishedGoodsInventoryRepository
    {
        private new readonly GreenBowlDbContext _context;

        public FinishedGoodsInventoryRepository(GreenBowlDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<FinishedGoodsInventory>> GetAvailableInventoryAsync()
        {
            return await _context.FinishedGoodsInventories
                .Include(f => f.Lot)
                    .ThenInclude(l => l!.Product)
                .Where(f => f.InventoryStatus == "Available" && f.Status == true)
                .ToListAsync();
        }

        public async Task<List<FinishedGoodsInventory>> GetAvailableStockAsync(int productId)
        {
            return await _context.FinishedGoodsInventories
                .Include(f => f.Lot)
                    .ThenInclude(l => l!.Product)
                .Where(f => f.Lot != null &&
                           f.Lot.ProductID == productId &&
                           f.InventoryStatus == "Available" &&
                           f.Status == true)
                .ToListAsync();
        }

        public async Task<List<FinishedGoodsInventory>> GetAvailableStockFIFOAsync(int productId)
        {
            return await _context.FinishedGoodsInventories
                .Include(f => f.Lot)
                    .ThenInclude(l => l!.Product)
                .Where(f => f.Lot != null &&
                           f.Lot.ProductID == productId &&
                           f.InventoryStatus == "Available" &&
                           (f.QuantityCases > 0 || f.QuantityPouches > 0) &&
                           f.Status == true)
                .OrderBy(f => f.ProductionDate)
                .ThenBy(f => f.Lot!.LotNumber)
                .ToListAsync();
        }

        public async Task<bool> UpdateInventoryQuantityAsync(int inventoryId, int casesSold, int pouchesSold)
        {
            var inventory = await _context.FinishedGoodsInventories
                .FirstOrDefaultAsync(f => f.FGInventoryID == inventoryId);

            if (inventory != null && 
                inventory.QuantityCases >= casesSold && 
                inventory.QuantityPouches >= pouchesSold)
            {
                inventory.QuantityCases -= casesSold;
                inventory.QuantityPouches -= pouchesSold;
                inventory.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task DeductQuantityAsync(int inventoryId, decimal quantity)
        {
            var inventory = await _context.FinishedGoodsInventories
                .FirstOrDefaultAsync(f => f.FGInventoryID == inventoryId);

            if (inventory != null)
            {
                // Assuming quantity refers to pouches
                int pouchesToDeduct = (int)quantity;
                inventory.QuantityPouches -= pouchesToDeduct;
                inventory.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<FinishedGoodsInventory>> GetByProductIdAsync(int productId)
        {
            return await _context.FinishedGoodsInventories
                .Include(f => f.Lot)
                    .ThenInclude(l => l!.Product)
                .Where(f => f.Lot != null && 
                           f.Lot.ProductID == productId && 
                           f.Status == true)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalAvailableQuantityAsync(int productId)
        {
            return await _context.FinishedGoodsInventories
                .Where(f => f.Lot != null &&
                           f.Lot.ProductID == productId &&
                           f.InventoryStatus == "Available" &&
                           f.Status == true)
                .SumAsync(f => f.QuantityCases + f.QuantityPouches);
        }

        public async Task<bool> UpdateStatusAsync(int inventoryId, string status)
        {
            var inventory = await _context.FinishedGoodsInventories
                .FirstOrDefaultAsync(f => f.FGInventoryID == inventoryId);

            if (inventory != null)
            {
                inventory.InventoryStatus = status;
                inventory.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}