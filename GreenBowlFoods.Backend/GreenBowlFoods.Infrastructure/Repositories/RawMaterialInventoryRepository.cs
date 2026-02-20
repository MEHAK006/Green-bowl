using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Data;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public class RawMaterialInventoryRepository 
        : Repository<RawMaterialInventory>, IRawMaterialInventoryRepository
    {
        public RawMaterialInventoryRepository(GreenBowlDbContext context) : base(context)
        {
        }

        public async Task<List<RawMaterialInventory>> GetAllAvailableWithDetailsAsync()
        {
            return await _context.RawMaterialInventories
                .Include(i => i.Material)
                .Include(i => i.Supplier)
                .Where(i => i.Status && (i.Quantity - i.QuantityUsed) > 0 && i.Material != null && i.Material.Status)
                .OrderBy(i => i.MaterialID)
                .ThenBy(i => i.ReceivingDate)
                .ToListAsync();
        }

        public async Task<RawMaterialInventory?> GetFirstByMaterialIdWithDetailsAsync(int materialId)
        {
            return await _context.RawMaterialInventories
                .Include(i => i.Material)
                .Include(i => i.Supplier)
                .Where(i => i.MaterialID == materialId && i.Status)
                .OrderBy(i => i.ReceivingDate)
                .FirstOrDefaultAsync();
        }

        // ✅ Low stock based on business rule (no ReorderLevel in DB)
        // Interface requires parameterless method, using default threshold of 10
        public async Task<List<RawMaterialInventory>> GetLowStockItemsAsync()
        {
            const decimal defaultLowStockThreshold = 10m;
            return await GetLowStockItemsAsync(defaultLowStockThreshold);
        }

        // Overload for custom threshold (use Quantity - QuantityUsed; QuantityRemaining is [NotMapped] and cannot be translated to SQL)
        public async Task<List<RawMaterialInventory>> GetLowStockItemsAsync(decimal lowStockThreshold)
        {
            return await _context.RawMaterialInventories
                .Include(i => i.Material)
                .Include(i => i.Supplier)
                .Where(i => (i.Quantity - i.QuantityUsed) < lowStockThreshold &&
                            i.Status == true)
                .OrderBy(i => i.Quantity - i.QuantityUsed)
                .ToListAsync();
        }

        // ✅ Expiring stock
        public async Task<List<RawMaterialInventory>> GetExpiringStockAsync(int daysThreshold)
        {
            var thresholdDate = DateTime.Today.AddDays(daysThreshold);

            return await _context.RawMaterialInventories
                .Include(i => i.Material)
                .Include(i => i.Supplier)
                .Where(i => i.ExpiryDate.HasValue &&
                            i.ExpiryDate.Value <= thresholdDate &&
                            i.Status == true)
                .OrderBy(i => i.ExpiryDate)
                .ToListAsync();
        }

        // ✅ FIFO stock (FEFO actually: ReceivingDate + ExpiryDate)
        public async Task<List<RawMaterialInventory>> GetAvailableStockFIFOAsync(int materialId)
        {
            return await _context.RawMaterialInventories
                .Include(i => i.Material)
                .Include(i => i.Supplier)
                .Where(i => i.MaterialID == materialId &&
                            i.QuantityRemaining > 0 &&
                            i.Status == true)
                .OrderBy(i => i.ReceivingDate)
                .ThenBy(i => i.ExpiryDate)
                .ToListAsync();
        }

        // ✅ All available stock
        public async Task<List<RawMaterialInventory>> GetAvailableStockAsync(int materialId)
        {
            return await _context.RawMaterialInventories
                .Include(i => i.Material)
                .Include(i => i.Supplier)
                .Where(i => i.MaterialID == materialId &&
                            i.QuantityRemaining > 0 &&
                            i.Status == true)
                .ToListAsync();
        }

        // ✅ Quantity update
        public async Task UpdateQuantityAsync(int inventoryId, decimal quantityUsed)
        {
            var inventory = await _context.RawMaterialInventories
                .FirstOrDefaultAsync(i => i.InventoryID == inventoryId && i.Status == true);

            if (inventory == null)
                throw new InvalidOperationException("Inventory record not found.");

            inventory.QuantityUsed += quantityUsed;
            inventory.UpdatedAt = DateTime.Now;

            // QuantityRemaining auto-calculated by DB
            await _context.SaveChangesAsync();
        }

        // ✅ Total available quantity - fixed nullable decimal handling
        public async Task<decimal> GetTotalAvailableQuantityAsync(int materialId)
        {
            return await _context.RawMaterialInventories
                .Where(i => i.MaterialID == materialId &&
                            i.Status == true)
                .SumAsync(i => (decimal?)i.QuantityRemaining) ?? 0m;
        }
    }
}