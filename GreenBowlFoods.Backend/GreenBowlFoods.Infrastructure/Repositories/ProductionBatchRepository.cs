using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Data;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public class ProductionBatchRepository : Repository<ProductionBatch>, IProductionBatchRepository
    {
        private new readonly GreenBowlDbContext _context;

        public ProductionBatchRepository(GreenBowlDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<ProductionBatch>> GetByLotIdAsync(int lotId)
        {
            return await _context.ProductionBatches
                .Where(b => b.LotID == lotId && b.Status == true)
                .Include(b => b.Lot)
                .Include(b => b.Recipe)
                .OrderBy(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<ProductionBatch?> GetBatchWithDetailsAsync(int batchId)
        {
            return await _context.ProductionBatches
                .Include(b => b.Lot)
                    .ThenInclude(l => l!.Product)
                .Include(b => b.Recipe)
                .Include(b => b.BatchIngredients!)
                    .ThenInclude(bi => bi.Inventory)
                .Include(b => b.EquipmentInspections)
                .Include(b => b.XRayChecks)
                .Include(b => b.ProcessingCCPs)
                .Include(b => b.QualityTests)
                .FirstOrDefaultAsync(b => b.BatchID == batchId);
        }

        public async Task<List<ProductionBatch>> GetBatchesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.ProductionBatches
                .Include(b => b.Lot)
                    .ThenInclude(l => l!.Product)
                .Include(b => b.Recipe)
                .Where(b => b.StartTimeBatching >= startDate && 
                           b.StartTimeBatching <= endDate &&
                           b.Status == true)
                .OrderByDescending(b => b.StartTimeBatching)
                .ToListAsync();
        }

        public async Task<string> GenerateBatchNumberAsync(string lotNumber)
        {
            // Get the last batch for this lot
            var lastBatch = await _context.ProductionBatches
                .Where(b => b.Lot != null && b.Lot.LotNumber == lotNumber)
                .OrderByDescending(b => b.CreatedAt)
                .FirstOrDefaultAsync();

            if (lastBatch?.Lot?.BatchSuffix == null)
            {
                return $"{lotNumber}A";
            }

            // Increment suffix: A->B, B->C, etc.
            char currentSuffix = lastBatch.Lot.BatchSuffix[0];
            char nextSuffix = (char)(currentSuffix + 1);
            
            return $"{lotNumber}{nextSuffix}";
        }

        public async Task<bool> BatchNumberExistsAsync(string batchNumber)
        {
            return await _context.ProductionBatches
                .AnyAsync(b => b.Lot != null && 
                              (b.Lot.LotNumber + b.Lot.BatchSuffix) == batchNumber);
        }

        public async Task<bool> UpdateAsync(ProductionBatch batch)
        {
            var existing = await _context.ProductionBatches
                .FirstOrDefaultAsync(b => b.BatchID == batch.BatchID);

            if (existing != null)
            {
                existing.EndTimeBatching = batch.EndTimeBatching;
                existing.StartTimeProcessing = batch.StartTimeProcessing;
                existing.EndTimeProcessing = batch.EndTimeProcessing;
                existing.BatchWeight = batch.BatchWeight;
                existing.PouchesProduced = batch.PouchesProduced;
                existing.CasesProduced = batch.CasesProduced;
                existing.UpdatedAt = DateTime.Now;
                existing.UpdatedBy = batch.UpdatedBy;

                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<int> GetTotalPouchesProducedByLotAsync(int lotId)
        {
            return await _context.ProductionBatches
                .Where(b => b.LotID == lotId && b.Status == true)
                .SumAsync(b => b.PouchesProduced ?? 0);
        }

        public async Task<int> GetTotalCasesProducedByLotAsync(int lotId)
        {
            return await _context.ProductionBatches
                .Where(b => b.LotID == lotId && b.Status == true)
                .SumAsync(b => b.CasesProduced ?? 0);
        }

        public async Task<List<ProductionBatch>> GetAllBatchesWithLotAndProductAsync()
        {
            return await _context.ProductionBatches
                .Where(b => b.Status == true)
                .Include(b => b.Lot)
                    .ThenInclude(l => l!.Product)
                .Include(b => b.Recipe)
                .OrderByDescending(b => b.StartTimeBatching ?? b.CreatedAt)
                .ToListAsync();
        }
    }
}