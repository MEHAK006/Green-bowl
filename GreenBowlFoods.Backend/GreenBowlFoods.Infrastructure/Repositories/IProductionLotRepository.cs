using GreenBowlFoods.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public interface IProductionLotRepository : IRepository<ProductionLot>
    {
        Task<string> GenerateBaseLotNumberAsync(DateTime productionDate);
        Task<bool> LotNumberExistsAsync(string lotNumber);
        Task<ProductionLot?> GetByLotNumberAsync(string lotNumber);
        Task<ProductionLot?> GetLotWithBatchesAsync(int lotId);
    }
}
