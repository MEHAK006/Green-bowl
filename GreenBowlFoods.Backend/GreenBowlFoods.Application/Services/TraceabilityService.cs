using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GreenBowlFoods.Application.Services
{
    public class TraceabilityService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TraceabilityService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // =========================
        // FORWARD TRACE
        // =========================
        public async Task<object> TraceForwardAsync(string lotCode)
        {
            // Try raw material lot (RawMaterialInventory.LotNumber)
            var rawMatches = await _unitOfWork.RawMaterialInventories
                .FindAsync(i => i.LotNumber == lotCode);
            var rawMaterialInventory = rawMatches.FirstOrDefault();

            if (rawMaterialInventory != null)
            {
                var batchIngredients = (await _unitOfWork.BatchIngredients
                    .FindAsync(bi => bi.InventoryID == rawMaterialInventory.InventoryID)).ToList();

                var batchIds = batchIngredients
                    .Select(bi => bi.BatchID)
                    .Distinct()
                    .ToList();

                var batches = new List<object>();

                foreach (var batchId in batchIds)
                {
                    var batch = await _unitOfWork.ProductionBatches.GetBatchWithDetailsAsync(batchId);
                    if (batch == null) continue;

                    var finishedGoods = await _unitOfWork.FinishedGoodsInventories
                        .FindAsync(fg => fg.LotID == batch.LotID);

                    var inventoryIds = finishedGoods.Select(fg => fg.FGInventoryID).ToList();

                    var shipmentItems = inventoryIds.Any()
                        ? await _unitOfWork.ShipmentItems.FindAsync(si => inventoryIds.Contains(si.FGInventoryID))
                        : new List<ShipmentItem>();

                    var shipmentIds = shipmentItems.Select(si => si.ShipmentID).Distinct().ToList();

                    var shipments = shipmentIds.Any()
                        ? await _unitOfWork.Shipments.FindAsync(s => shipmentIds.Contains(s.ShipmentID))
                        : new List<Shipment>();

                    batches.Add(new
                    {
                        BatchId = batch.BatchID,
                        BatchNumber = batch.BatchNumber,
                        StartTime = batch.StartTimeBatching,
                        EndTime = batch.EndTimeProcessing,
                        FinishedGoods = finishedGoods.Select(fg => new
                        {
                            fg.FGInventoryID,
                            LotNumber = fg.Lot?.LotNumber,
                            fg.QuantityCases,
                            fg.QuantityPouches,
                            fg.CreatedAt,
                            fg.InventoryStatus
                        }).ToList(),
                        Shipments = shipments.Select(s => new
                        {
                            s.ShipmentID,
                            s.ShipmentDate,
                            s.Carrier,
                            s.BOLNumber,
                            Status = s.ShipmentStatus
                        }).ToList()
                    });
                }

                return new
                {
                    TraceType = "Forward",
                    SourceLotCode = lotCode,
                    SourceType = "RawMaterial",
                    MaterialName = rawMaterialInventory.Material?.MaterialName,
                    ReceivedAt = rawMaterialInventory.ReceivingDate,
                    Batches = batches
                };
            }

            // Try production lot (ProductionLot.LotNumber)
            var lotMatches = await _unitOfWork.ProductionLots.FindAsync(l => l.LotNumber == lotCode);
            var lot = lotMatches.FirstOrDefault();
            if (lot != null)
            {
                var batchesList = (await _unitOfWork.ProductionBatches.FindAsync(b => b.LotID == lot.LotID)).ToList();

                var finishedGoods = await _unitOfWork.FinishedGoodsInventories
                    .FindAsync(fg => fg.LotID == lot.LotID);

                var inventoryIds = finishedGoods.Select(fg => fg.FGInventoryID).ToList();

                var shipmentItems = inventoryIds.Any()
                    ? await _unitOfWork.ShipmentItems.FindAsync(si => inventoryIds.Contains(si.FGInventoryID))
                    : new List<ShipmentItem>();

                var shipmentIds = shipmentItems.Select(si => si.ShipmentID).Distinct().ToList();

                var shipments = shipmentIds.Any()
                    ? await _unitOfWork.Shipments.FindAsync(s => shipmentIds.Contains(s.ShipmentID))
                    : new List<Shipment>();

                return new
                {
                    TraceType = "Forward",
                    SourceLotCode = lotCode,
                    SourceType = "ProductionLot",
                    Lot = new
                    {
                        lot.LotID,
                        lot.LotNumber,
                        lot.ProductionDate,
                        Product = lot.Product?.ProductName
                    },
                    Batches = batchesList.Select(b => new
                    {
                        b.BatchID,
                        b.BatchNumber,
                        StartTime = b.StartTimeBatching,
                        EndTime = b.EndTimeProcessing
                    }).ToList(),
                    FinishedGoods = finishedGoods.Select(fg => new
                    {
                        fg.FGInventoryID,
                        LotNumber = fg.Lot?.LotNumber,
                        fg.QuantityCases,
                        fg.QuantityPouches,
                        fg.CreatedAt,
                        fg.InventoryStatus
                    }).ToList(),
                    Shipments = shipments.Select(s => new
                    {
                        s.ShipmentID,
                        s.ShipmentDate,
                        s.Carrier,
                        s.BOLNumber,
                        Status = s.ShipmentStatus
                    }).ToList()
                };
            }

            // Try finished goods matching lot number
            var fgMatches = await _unitOfWork.FinishedGoodsInventories
                .FindAsync(fg => fg.Lot != null && fg.Lot.LotNumber == lotCode);
            var fg = fgMatches.FirstOrDefault();
            if (fg != null)
            {
                var batchList = (await _unitOfWork.ProductionBatches.FindAsync(b => b.LotID == fg.LotID)).ToList();

                var inventoryIds = new List<int> { fg.FGInventoryID };
                var shipmentItems2 = await _unitOfWork.ShipmentItems
                    .FindAsync(si => inventoryIds.Contains(si.FGInventoryID));

                var shipmentIds2 = shipmentItems2.Select(si => si.ShipmentID).Distinct().ToList();

                var shipments2 = shipmentIds2.Any()
                    ? await _unitOfWork.Shipments.FindAsync(s => shipmentIds2.Contains(s.ShipmentID))
                    : new List<Shipment>();

                return new
                {
                    TraceType = "Forward",
                    SourceLotCode = lotCode,
                    SourceType = "FinishedGoods",
                    FinishedGood = new
                    {
                        fg.FGInventoryID,
                        LotNumber = fg.Lot?.LotNumber,
                        fg.QuantityCases,
                        fg.QuantityPouches,
                        fg.CreatedAt,
                        fg.InventoryStatus
                    },
                    ProductionBatches = batchList.Select(b => new
                    {
                        b.BatchID,
                        b.BatchNumber,
                        StartTime = b.StartTimeBatching,
                        EndTime = b.EndTimeProcessing
                    }).ToList(),
                    Shipments = shipments2.Select(s => new
                    {
                        s.ShipmentID,
                        s.ShipmentDate,
                        s.Carrier,
                        s.BOLNumber,
                        Status = s.ShipmentStatus
                    }).ToList()
                };
            }

            return new { Message = "Lot code not found" };
        }

        // =========================
        // BACKWARD TRACE
        // =========================
        public async Task<object> TraceBackwardAsync(string lotCode)
        {
            var finishedGoodsMatches = await _unitOfWork.FinishedGoodsInventories
                .FindAsync(fg => fg.Lot != null && fg.Lot.LotNumber == lotCode);
            var finishedGoods = finishedGoodsMatches.FirstOrDefault();

            if (finishedGoods == null)
                return new { Message = "Lot code not found" };

            var batches = (await _unitOfWork.ProductionBatches.FindAsync(b => b.LotID == finishedGoods.LotID)).ToList();

            var ingredients = new List<object>();

            foreach (var batch in batches)
            {
                var batchIngredients = (await _unitOfWork.BatchIngredients
                    .FindAsync(bi => bi.BatchID == batch.BatchID)).ToList();

                var inventoryIds = batchIngredients.Select(bi => bi.InventoryID).Distinct().ToList();

                var inventories = inventoryIds.Any()
                    ? await _unitOfWork.RawMaterialInventories.FindAsync(i => inventoryIds.Contains(i.InventoryID))
                    : new List<RawMaterialInventory>();

                var inventoryMap = inventories.ToDictionary(i => i.LotNumber, i => i);

                foreach (var bi in batchIngredients)
                {
                    var inv = inventories.FirstOrDefault(x => x.InventoryID == bi.InventoryID);
                    inventoryMap.TryGetValue(inv?.LotNumber ?? string.Empty, out var matchedInv);

                    ingredients.Add(new
                    {
                        MaterialName = matchedInv?.Material?.MaterialName,
                        LotNumber = matchedInv?.LotNumber,
                        QuantityUsed = bi.QuantityUsed,
                        UsedAt = bi.CreatedAt,
                        InventoryDetails = matchedInv != null ? new
                        {
                            matchedInv.InventoryID,
                            matchedInv.LotNumber,
                            matchedInv.Quantity,
                            matchedInv.QuantityRemaining,
                            matchedInv.ReceivingDate
                        } : null,
                        BatchId = batch.BatchID
                    });
                }
            }

            return new
            {
                TraceType = "Backward",
                SourceLotCode = lotCode,
                ProductionBatches = batches.Select(b => new
                {
                    b.BatchID,
                    b.BatchNumber,
                    StartTime = b.StartTimeBatching,
                    EndTime = b.EndTimeProcessing
                }).ToList(),
                RawMaterials = ingredients
            };
        }
    }
}
