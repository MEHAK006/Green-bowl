using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Repositories;
using System;
using System.Threading.Tasks;

namespace GreenBowlFoods.Application.Services
{
    public class ProductionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LotGenerationService _lotGenerationService;
        private readonly InventoryService _inventoryService;
        private readonly AuditService _auditService;

        public ProductionService(
            IUnitOfWork unitOfWork,
            LotGenerationService lotGenerationService,
            InventoryService inventoryService,
            AuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _lotGenerationService = lotGenerationService;
            _inventoryService = inventoryService;
            _auditService = auditService;
        }

        // ========================= LOT =========================

        public async Task<ProductionLot> CreateProductionLotAsync(
            int productId,
            DateTime productionDate,
            int userId)
        {
            var lotNumber = await _lotGenerationService.GenerateLotNumberAsync(productionDate);

            var lot = new ProductionLot
            {
                LotNumber = lotNumber,
                ProductionDate = productionDate,
                ProductID = productId,
                LotStatus = "In Progress",
                Status = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ProductionLots.AddAsync(lot);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "ProductionLot",
                entityId: (lot.LotId?.ToString() ?? string.Empty),
                action: "CREATE",
                userId: userId,
                userName: string.Empty,
                oldValues: null,
                newValues: new { lot.LotID, lot.LotNumber },
                ipAddress: null,
                notes: $"Lot {lotNumber} created");

            return lot;
        }

        // ========================= BATCH =========================

        public async Task<ProductionBatch> CreateBatchAsync(
            int lotId,
            int recipeId,
            decimal plannedQuantity,
            int? equipmentId,
            int supervisorId)
        {
            var lot = await _unitOfWork.ProductionLots.GetByIdAsync(lotId);
            if (lot == null || !lot.Status)
                throw new Exception("Production lot not found or inactive");

            var batch = new ProductionBatch
            {
                LotID = lotId,
                RecipeID = recipeId,
                BatchWeight = plannedQuantity,
                StartTimeBatching = DateTime.UtcNow,
                PouchesProduced = 0,
                CasesProduced = 0,
                Status = true,
                CreatedBy = supervisorId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ProductionBatches.AddAsync(batch);
            await _unitOfWork.SaveChangesAsync();

            await _audit_service_log_batch_created(batch, supervisorId);

            return batch;
        }

        private async Task _audit_service_log_batch_created(ProductionBatch batch, int userId)
        {
            await _auditService.LogAsync(
                entityType: "ProductionBatch",
                entityId: batch.BatchID.ToString(),
                action: "CREATE",
                userId: userId,
                userName: string.Empty,
                oldValues: null,
                newValues: new { batch.BatchID, batch.LotID, batch.RecipeID },
                ipAddress: null,
                notes: $"Batch created (id: {batch.BatchID})"
            );
        }

        // ========================= MATERIAL USAGE =========================

        public async Task RecordBatchUsageAsync(int batchId, int userId)
        {
            var batch = await _unitOfWork.ProductionBatches.GetBatchWithDetailsAsync(batchId);

            if (batch == null || batch.Recipe == null)
                throw new Exception("Invalid batch or recipe not found");

            if (!batch.Status)
                throw new Exception("Batch is not active");

            foreach (var ingredient in batch.Recipe.RecipeIngredients)
            {
                var requiredQty = ingredient.QuantityRequired;

                var success = await _inventory_service_deduct_fifo(
                    ingredient.MaterialID,
                    requiredQty,
                    batchId,
                    userId);

                if (!success)
                    throw new Exception($"Insufficient stock for material: {ingredient.Material?.MaterialName}");
            }

            await _auditService.LogAsync(
                entityType: "ProductionBatch",
                entityId: batchId.ToString(),
                action: "MATERIAL_CONSUMPTION",
                userId: userId,
                userName: string.Empty,
                oldValues: null,
                newValues: null,
                ipAddress: null,
                notes: "Recipe materials consumed");
        }

        private async Task<bool> _inventory_service_deduct_fifo(int materialId, decimal requiredQty, int batchId, int userId)
        {
            // InventoryService requires a userName string parameter; provide empty string when not available.
            return await _inventoryService.DeductInventoryFIFOAsync(
                materialId,
                requiredQty,
                batchId,
                userId,
                string.Empty,
                null);
        }

        // ========================= CLOSE BATCH =========================

        public async Task CloseBatchAsync(int batchId, decimal actualQuantity, int userId)
        {
            var batch = await _unitOfWork.ProductionBatches
                .GetBatchWithDetailsAsync(batchId);

            if (batch == null)
                throw new Exception("Batch not found");

            if (!batch.Status)
                throw new Exception("Only active batches can be closed");

            var planned = batch.BatchWeight ?? 0m;

            var yieldPercentage = planned > 0
                ? Math.Round((actualQuantity / planned) * 100, 2)
                : 0m;

            // Record actuals: set BatchWeight to actual produced, and simple pouch/case mapping
            batch.BatchWeight = actualQuantity;
            batch.PouchesProduced = (int)Math.Round(actualQuantity);
            batch.CasesProduced = 0;
            batch.EndTimeProcessing = DateTime.UtcNow;
            batch.UpdatedBy = userId;
            batch.UpdatedAt = DateTime.UtcNow;
            batch.Status = false; // mark as completed/inactive

            _unitOfWork.ProductionBatches.Update(batch);

            // ===== Finished Goods Inventory =====
            var finishedGoods = new FinishedGoodsInventory
            {
                LotID = batch.LotID,
                QuantityCases = 0,
                QuantityPouches = (int)Math.Round(actualQuantity),
                Location = null,
                ProductionDate = DateTime.UtcNow,
                InventoryStatus = "Available",
                Status = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.FinishedGoodsInventories.AddAsync(finishedGoods);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "ProductionBatch",
                entityId: batchId.ToString(),
                action: "CLOSE_BATCH",
                userId: userId,
                userName: string.Empty,
                oldValues: new { Planned = planned },
                newValues: new { Actual = actualQuantity, Yield = yieldPercentage },
                ipAddress: null,
                notes: "Batch closed");

            await _auditService.LogAsync(
                entityType: "FinishedGoodsInventory",
                entityId: finishedGoods.FGInventoryID.ToString(),
                action: "CREATE",
                userId: userId,
                userName: string.Empty,
                oldValues: null,
                newValues: finishedGoods,
                ipAddress: null,
                notes: $"FG created for lot {batch.LotID}");
        }

        // ========================= METRICS =========================

        public async Task<decimal> CalculateYieldPercentageAsync(int batchId)
        {
            var batch = await _unitOfWork.ProductionBatches.GetByIdAsync(batchId);
            if (batch == null)
                return 0m;

            var planned = batch.BatchWeight ?? 0m;
            if (planned == 0m)
                return 0m;

            // If BatchWeight currently holds the actual (post-close), this may not reflect planned.
            // This computes based on whatever is stored as BatchWeight.
            return Math.Round((batch.BatchWeight ?? 0m) / planned * 100, 2);
        }
    }
}
