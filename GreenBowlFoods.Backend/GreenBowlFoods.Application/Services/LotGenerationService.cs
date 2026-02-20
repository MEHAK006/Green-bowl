using System;
using System.Threading.Tasks;
using GreenBowlFoods.Infrastructure.Repositories;

namespace GreenBowlFoods.Application.Services
{
    public class LotGenerationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LotGenerationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<string> GenerateLotNumberAsync(DateTime productionDate)
        {
            return await _unitOfWork.ProductionLots
                .GenerateBaseLotNumberAsync(productionDate);
        }

        public async Task<string> GenerateBatchNumberAsync(DateTime productionDate)
        {
            var baseLot = await GenerateLotNumberAsync(productionDate);

            var batchNumber = await _unitOfWork.ProductionBatches
                .GenerateBatchNumberAsync(baseLot);

            int guard = 0;

            while (await _unitOfWork.ProductionBatches.BatchNumberExistsAsync(batchNumber))
            {
                batchNumber = IncrementBatchNumber(batchNumber);
                guard++;

                if (guard > 1000)
                    throw new InvalidOperationException("Batch number generation overflow");
            }

            return batchNumber;
        }

        private string IncrementBatchNumber(string batchNumber)
        {
            var numeric = batchNumber.Substring(0, 8); // YYYYMMDD
            var suffix = batchNumber.Length > 8 ? batchNumber.Substring(8) : string.Empty;

            if (string.IsNullOrEmpty(suffix))
                return numeric + "A";

            char last = suffix[^1];

            if (last == 'Z')
                return numeric + suffix + "A";   // e.g. 20260214Z -> 20260214ZA

            return numeric + suffix[..^1] + (char)(last + 1);
        }
    }
}
