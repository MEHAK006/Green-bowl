using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GreenBowlFoods.Application.Services;
using GreenBowlFoods.Web.Models;
using System.Security.Claims;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly InventoryService _inventoryService;
        private readonly GreenBowlFoods.Infrastructure.Repositories.IUnitOfWork _unitOfWork;

        public InventoryController(InventoryService inventoryService, GreenBowlFoods.Infrastructure.Repositories.IUnitOfWork unitOfWork)
        {
            _inventoryService = inventoryService;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("receive")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> ReceiveInbound([FromBody] ReceiveInventoryRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var inventory = await _inventoryService.ReceiveRawMaterialAsync(
                    request.MaterialId,
                    request.InboundShipmentId,
                    request.LotNumber,
                    request.Quantity,
                    null,
                    null,
                    request.StorageLocation,
                    DateTime.UtcNow,
                    request.ManufactureDate,
                    request.ExpiryDate,
                    null,
                    userId,
                    "User");

                return Ok(new { message = "Inventory received successfully", inventoryId = inventory.InventoryID });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("low-stock")]
        [Authorize(Roles = "Admin,Warehouse,ProductionSupervisor")]
        public async Task<IActionResult> GetLowStock()
        {
            var items = await _unitOfWork.RawMaterialInventories.GetLowStockItemsAsync(100);
            var list = items.Select(i => new
            {
                InventoryId = i.InventoryID,
                MaterialId = i.MaterialID,
                Material = new
                {
                    MaterialId = i.Material?.MaterialID ?? 0,
                    Name = i.Material?.MaterialName ?? "",
                    ReorderLevel = 0m,
                    Unit = i.Material?.UnitOfMeasure ?? ""
                },
                QuantityAvailable = i.Quantity - i.QuantityUsed,
                LotNumber = i.LotNumber ?? ""
            }).ToList();
            return Ok(list);
        }

        [HttpGet("expiring")]
        [Authorize(Roles = "Admin,Warehouse,QA")]
        public async Task<IActionResult> GetExpiringItems([FromQuery] int days = 30)
        {
            var items = await _inventoryService.GetExpiringItemsAsync(days);
            return Ok(items);
        }

        [HttpPost("{inventoryId}/qc-hold")]
        [Authorize(Roles = "Admin,QA")]
        public async Task<IActionResult> PutOnQCHold(int inventoryId, [FromBody] QCHoldRequest request)
        {
            var userId = GetCurrentUserId();
            await _inventoryService.DeactivateInventoryAsync(inventoryId, userId, "User");
            return Ok(new { message = "Inventory put on QC hold" });
        }

        [HttpPost("{inventoryId}/qc-release")]
        [Authorize(Roles = "Admin,QA")]
        public async Task<IActionResult> ReleaseFromQCHold(int inventoryId, [FromBody] QCReleaseRequest request)
        {
            // QC release functionality would need to be implemented in InventoryService
            // For now, this endpoint acknowledges the request
            return Ok(new { message = "QC hold release request processed" });
        }

        [HttpGet("material/{materialId}/quantity")]
        public async Task<IActionResult> GetAvailableQuantity(int materialId)
        {
            var quantity = await _inventoryService.GetTotalAvailableQuantityAsync(materialId);
            return Ok(new { materialId, availableQuantity = quantity });
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
        }

        // ===== MATERIALS API =====

        [HttpGet("materials/available")]
        public async Task<IActionResult> GetAvailableMaterials()
        {
            var inventories = await _unitOfWork.RawMaterialInventories.GetAllAvailableWithDetailsAsync();
            var list = new List<object>();
            foreach (var inv in inventories)
            {
                var material = inv.Material;
                var supplier = inv.Supplier;
                var qtyRemaining = (inv.Quantity - inv.QuantityUsed);
                list.Add(new
                {
                    MaterialId = inv.MaterialID,
                    InventoryId = inv.InventoryID,
                    MaterialName = material?.MaterialName ?? "",
                    MaterialCode = $"MAT-{inv.MaterialID}",
                    Category = material?.Category ?? "",
                    Quantity = qtyRemaining,
                    Unit = material?.UnitOfMeasure ?? "",
                    IsActive = inv.Status,
                    LotNumber = inv.LotNumber ?? "",
                    ExpiryDate = inv.ExpiryDate,
                    StorageLocation = inv.Location ?? "",
                    TemperatureType = material?.StorageCondition ?? "",
                    Supplier = supplier?.SupplierName ?? "",
                    ReorderLevel = 0m,
                    InvoiceNumber = inv.InvoiceNumber ?? ""
                });
            }
            return Ok(list);
        }

        [HttpGet("materials/{id}")]
        public async Task<IActionResult> GetMaterialById(int id)
        {
            var material = await _unitOfWork.RawMaterials.GetByIdAsync(id);
            if (material == null) return NotFound();

            var qty = await _inventoryService.GetTotalAvailableQuantityAsync(material.MaterialID);
            var firstInv = await _unitOfWork.RawMaterialInventories.GetFirstByMaterialIdWithDetailsAsync(id);

            var result = new
            {
                MaterialId = material.MaterialID,
                MaterialName = material.MaterialName,
                MaterialCode = $"MAT-{material.MaterialID}",
                Category = material.Category ?? "",
                Quantity = qty,
                Unit = material.UnitOfMeasure ?? "",
                IsActive = material.Status,
                LotNumber = firstInv?.LotNumber ?? "",
                ExpiryDate = firstInv?.ExpiryDate,
                StorageLocation = firstInv?.Location ?? "",
                TemperatureType = material.StorageCondition ?? "",
                Supplier = firstInv?.Supplier?.SupplierName ?? "",
                ReorderLevel = 0m,
                InvoiceNumber = firstInv?.InvoiceNumber ?? "",
                CreatedAt = material.CreatedAt,
                UpdatedAt = material.UpdatedAt,
                Location = firstInv?.Location ?? "",
                SupplierName = firstInv?.Supplier?.SupplierName ?? "",
                LastUpdated = material.UpdatedAt
            };

            return Ok(result);
        }

        [HttpPut("materials/{id}")]
        public async Task<IActionResult> UpdateMaterial(int id, [FromBody] UpdateMaterialDto dto)
        {
            var material = await _unitOfWork.RawMaterials.GetByIdAsync(id);
            if (material == null) return NotFound();

            if (!string.IsNullOrEmpty(dto.Name)) material.MaterialName = dto.Name;
            if (dto.Category != null) material.Category = dto.Category;
            if (dto.Unit != null) material.UnitOfMeasure = dto.Unit;
            if (dto.TemperatureType != null) material.StorageCondition = dto.TemperatureType;
            material.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.RawMaterials.Update(material);
            await _unitOfWork.SaveChangesAsync();
            return Ok(new { Success = true, Message = "Material updated successfully" });
        }

        [HttpDelete("materials/{id}")]
        public async Task<IActionResult> DeleteMaterial(int id)
        {
            var material = await _unitOfWork.RawMaterials.GetByIdAsync(id);
            if (material == null) return NotFound();

            material.Status = false;
            material.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.RawMaterials.Update(material);
            await _unitOfWork.SaveChangesAsync();
            return Ok(new { Success = true, Message = "Material deactivated successfully" });
        }

        public class UpdateMaterialDto
        {
            public string? Name { get; set; }
            public string? Category { get; set; }
            public string? Unit { get; set; }
            public string? TemperatureType { get; set; }
        }

        // Minimal create endpoint to support POST from the web client
        public class CreateRawMaterialDto
        {
            public string MaterialName { get; set; }
            public string MaterialCode { get; set; }
            public string Category { get; set; }
            public decimal Quantity { get; set; }
            public string Unit { get; set; }
            public decimal UnitPrice { get; set; }
            public string Supplier { get; set; }
            public string SupplierCode { get; set; }
            public DateTime ReceivedDate { get; set; }
            public DateTime? ExpiryDate { get; set; }
            public decimal ReorderLevel { get; set; }
            public string StorageLocation { get; set; }
            public decimal? StorageTemperature { get; set; }
            public string TemperatureType { get; set; }
            public string BatchNumber { get; set; }
            public string LotNumber { get; set; }
            public string InvoiceNumber { get; set; }
            public string Allergens { get; set; }
            public string Notes { get; set; }
            public string ReceivedBy { get; set; }
        }

        [HttpPost("materials")]
        public async Task<IActionResult> CreateMaterial([FromBody] CreateRawMaterialDto request)
        {
            if (request == null || string.IsNullOrEmpty(request.MaterialName))
                return BadRequest(new { Success = false, Message = "Invalid request" });

            var material = new GreenBowlFoods.Domain.Entities.RawMaterial
            {
                MaterialName = request.MaterialName,
                Category = request.Category ?? string.Empty,
                UnitOfMeasure = request.Unit ?? string.Empty,
                StorageCondition = string.Empty,
                AllergenFlag = !string.IsNullOrEmpty(request.Allergens),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = true
            };

            await _unitOfWork.RawMaterials.AddAsync(material);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { Success = true, Message = "Raw material created successfully", MaterialId = material.MaterialID });
        }
    }
}
