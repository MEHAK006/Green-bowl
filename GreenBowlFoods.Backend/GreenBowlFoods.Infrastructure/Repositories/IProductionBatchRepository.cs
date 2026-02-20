using GreenBowlFoods.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GreenBowlFoods.Infrastructure.Repositories
{
    public interface IProductionBatchRepository : IRepository<ProductionBatch>
    {
        Task<string> GenerateBatchNumberAsync(string baseLotNumber);
        Task<bool> BatchNumberExistsAsync(string batchNumber);
        Task<ProductionBatch?> GetBatchWithDetailsAsync(int batchId);
        Task<List<ProductionBatch>> GetAllBatchesWithLotAndProductAsync();
    }
}
