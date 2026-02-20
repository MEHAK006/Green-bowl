using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GreenBowlFoods.Application.Services
{
    public class InventoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AuditService _auditService;

        public InventoryService(IUnitOfWork unitOfWork, AuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
        }

        // =====================================================
        // RECEIVE RAW MATERIAL INTO INVENTORY
        // =====================================================
        public async Task<RawMaterialInventory> ReceiveRawMaterialAsync(
            int materialId,
            int supplierId,
            string lotNumber,
            decimal quantity,
            decimal? weightPerUnit,
            decimal? totalWeight,
            string? location,
            DateTime receivingDate,
            DateTime? productionDate,
            DateTime? expiryDate,
            string? invoiceNumber,
            int userId,
            string userName,
            string? ipAddress = null
        )
        {
            var inventory = new RawMaterialInventory
            {
                MaterialID = materialId,
                SupplierID = supplierId,
                LotNumber = lotNumber,
                Quantity = quantity,
                WeightPerUnit = weightPerUnit,
                TotalWeight = totalWeight,
                Location = location,
                ReceivingDate = receivingDate,
                ProductionDate = productionDate,
                ExpiryDate = expiryDate,
                InvoiceNumber = invoiceNumber,
                QuantityUsed = 0,
                Status = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedBy = userId,
                UpdatedBy = userId
            };

            await _unitOfWork.RawMaterialInventories.AddAsync(inventory);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "RawMaterialInventory",
                entityId: inventory.InventoryID.ToString(),
                action: "Create",
                userId: userId,
                userName: userName,
                oldValues: null,
                newValues: inventory,
                ipAddress: ipAddress,
                notes: "Raw material received into inventory"
            );

            return inventory;
        }

        // =====================================================
        // FIFO DEDUCTION FOR PRODUCTION BATCH
        // =====================================================
        public async Task<bool> DeductInventoryFIFOAsync(
            int materialId,
            decimal requiredQuantity,
            int batchId,
            int userId,
            string userName,
            string? ipAddress = null
        )
        {
            // FIFO = order by ReceivingDate
            var availableStock = await _unitOfWork.RawMaterialInventories.FindAsync(
                r => r.MaterialID == materialId
                  && r.Status == true
                  && r.QuantityRemaining > 0
            );

            var fifoStock = availableStock
                .OrderBy(r => r.ReceivingDate)
                .ToList();

            decimal remaining = requiredQuantity;

            foreach (var stock in fifoStock)
            {
                if (remaining <= 0)
                    break;

                var availableQty = stock.QuantityRemaining ?? 0;
                if (availableQty <= 0)
                    continue;

                var deductQty = Math.Min(availableQty, remaining);

                // Create BatchIngredientsUsed record
                var usage = new BatchIngredient
                {
                    BatchID = batchId,
                    InventoryID = stock.InventoryID,
                    QuantityUsed = deductQty,
                    HygieneCheck = true,
                    Status = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedBy = userId,
                    UpdatedBy = userId
                };

                await _unitOfWork.BatchIngredients.AddAsync(usage);


                // Update inventory usage
                stock.QuantityUsed += deductQty;
                stock.UpdatedAt = DateTime.UtcNow;
                stock.UpdatedBy = userId;

                _unitOfWork.RawMaterialInventories.Update(stock);

                remaining -= deductQty;
            }

            if (remaining > 0)
                return false; // insufficient stock

            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "ProductionBatch",
                entityId: batchId.ToString(),
                action: "ConsumeInventory",
                userId: userId,
                userName: userName,
                oldValues: null,
                newValues: new { MaterialID = materialId, Required = requiredQuantity },
                ipAddress: ipAddress,
                notes: "FIFO inventory deduction for production batch"
            );

            return true;
        }

        // =====================================================
        // LOW STOCK
        // =====================================================
        public async Task<List<RawMaterialInventory>> GetLowStockItemsAsync(decimal threshold)
        {
            // Use (Quantity - QuantityUsed); QuantityRemaining is [NotMapped] and cannot be translated to SQL
            var items = await _unitOfWork.RawMaterialInventories.FindAsync(
                r => r.Status == true && (r.Quantity - r.QuantityUsed) <= threshold
            );

            return items.ToList();
        }

        // =====================================================
        // EXPIRING STOCK
        // =====================================================
        public async Task<List<RawMaterialInventory>> GetExpiringItemsAsync(int days)
        {
            var expiryDate = DateTime.UtcNow.AddDays(days);

            var items = await _unitOfWork.RawMaterialInventories.FindAsync(
                r => r.Status == true
                  && r.ExpiryDate != null
                  && r.ExpiryDate <= expiryDate
            );

            return items.ToList();
        }

        // =====================================================
        // TOTAL AVAILABLE
        // =====================================================
        public async Task<decimal> GetTotalAvailableQuantityAsync(int materialId)
        {
            var items = await _unitOfWork.RawMaterialInventories.FindAsync(
                r => r.MaterialID == materialId && r.Status == true
            );

            return items.Sum(i => i.QuantityRemaining ?? 0);
        }

        // =====================================================
        // SOFT DELETE INVENTORY
        // =====================================================
        public async Task<bool> DeactivateInventoryAsync(
            int inventoryId,
            int userId,
            string userName,
            string? ipAddress = null
        )
        {
            var inventory = await _unitOfWork.RawMaterialInventories.GetByIdAsync(inventoryId);
            if (inventory == null)
                return false;

            inventory.Status = false;
            inventory.UpdatedAt = DateTime.UtcNow;
            inventory.UpdatedBy = userId;

            _unitOfWork.RawMaterialInventories.Update(inventory);
            await _unitOfWork.SaveChangesAsync();

            await _auditService.LogAsync(
                entityType: "RawMaterialInventory",
                entityId: inventoryId.ToString(),
                action: "Deactivate",
                userId: userId,
                userName: userName,
                oldValues: null,
                newValues: inventory,
                ipAddress: ipAddress,
                notes: "Inventory deactivated"
            );

            return true;
        }
    }
}
