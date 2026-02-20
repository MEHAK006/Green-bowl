using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Data;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public class ProductionLotRepository : Repository<ProductionLot>, IProductionLotRepository
    {
        private new readonly GreenBowlDbContext _context;

        public ProductionLotRepository(GreenBowlDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ProductionLot?> GetByLotNumberAsync(string lotNumber)
        {
            return await _context.ProductionLots
                .Include(l => l.Product)
                .Include(l => l.Supervisor)
                .FirstOrDefaultAsync(l => l.LotNumber == lotNumber);
        }

        public async Task<ProductionLot?> GetLotWithBatchesAsync(int lotId)
        {
            return await _context.ProductionLots
                .Include(l => l.Product)
                .Include(l => l.Supervisor)
                .FirstOrDefaultAsync(l => l.LotID == lotId);
        }

        public async Task<List<ProductionLot>> GetByProductIdAsync(int productId)
        {
            return await _context.ProductionLots
                .Include(l => l.Product)
                .Include(l => l.Supervisor)
                .Where(l => l.ProductID == productId && l.Status == true)
                .OrderByDescending(l => l.ProductionDate)
                .ToListAsync();
        }

        public async Task<List<ProductionLot>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.ProductionLots
                .Include(l => l.Product)
                .Include(l => l.Supervisor)
                .Where(l => l.ProductionDate >= startDate && 
                           l.ProductionDate <= endDate &&
                           l.Status == true)
                .OrderByDescending(l => l.ProductionDate)
                .ToListAsync();
        }

        public async Task<string> GenerateBaseLotNumberAsync(DateTime productionDate)
        {
            var maxLotNumber = await _context.ProductionLots
                .Where(l => l.ProductionDate.Date == productionDate.Date)
                .MaxAsync(l => (int?)l.BaseLotNumber) ?? 0;

            var nextNumber = maxLotNumber + 1;
            return nextNumber.ToString("D3"); // Returns as 3-digit string: 001, 002, etc.
        }

        public async Task<string> GenerateLotNumberAsync(int productId, DateTime productionDate, string batchSuffix)
        {
            var baseLotNumber = await GenerateBaseLotNumberAsync(productionDate);
            var dateString = productionDate.ToString("yyMMdd");
            return $"{productId:D3}{dateString}{baseLotNumber}{batchSuffix}";
        }

        public async Task<bool> LotNumberExistsAsync(string lotNumber)
        {
            return await _context.ProductionLots
                .AnyAsync(l => l.LotNumber == lotNumber);
        }

        public async Task<bool> UpdateStatusAsync(int lotId, string status)
        {
            var lot = await _context.ProductionLots
                .FirstOrDefaultAsync(l => l.LotID == lotId);

            if (lot != null)
            {
                lot.LotStatus = status;
                lot.UpdatedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}