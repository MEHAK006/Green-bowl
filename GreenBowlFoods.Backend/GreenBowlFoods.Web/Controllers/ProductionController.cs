using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GreenBowlFoods.Application.Services;
using GreenBowlFoods.Web.Models;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductionController : ControllerBase
    {
        private readonly ProductionService _productionService;
        private readonly GreenBowlFoods.Infrastructure.Repositories.IUnitOfWork _unitOfWork;

        public ProductionController(ProductionService productionService, GreenBowlFoods.Infrastructure.Repositories.IUnitOfWork unitOfWork)
        {
            _productionService = productionService;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("lot")]
        [Authorize(Roles = "Admin,ProductionSupervisor")]
        public async Task<IActionResult> CreateLot([FromBody] CreateLotRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var lot = await _productionService.CreateProductionLotAsync(
                    request.ProductId,
                    request.ProductionDate,
                    userId);

                return Ok(new
                {
                    message = "Production lot created successfully",
                    lotId = lot.LotId,
                    lotNumber = lot.LotNumber
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("batch")]
        [Authorize(Roles = "Admin,ProductionSupervisor")]
        public async Task<IActionResult> CreateBatch([FromBody] CreateBatchRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var batch = await _productionService.CreateBatchAsync(
                    request.LotId,
                    request.RecipeId,
                    request.PlannedQuantity,
                    request.EquipmentId,
                    userId);

                return Ok(new
                {
                    message = "Production batch created successfully",
                    batchId = batch.BatchId,
                    batchNumber = batch.BatchNumber
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("batch/{batchId}/record-usage")]
        [Authorize(Roles = "Admin,ProductionSupervisor")]
        public async Task<IActionResult> RecordBatchUsage(int batchId)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _productionService.RecordBatchUsageAsync(batchId, userId);
                return Ok(new { message = "Batch usage recorded successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("batch/{batchId}/close")]
        [Authorize(Roles = "Admin,ProductionSupervisor")]
        public async Task<IActionResult> CloseBatch(int batchId, [FromBody] CloseBatchRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _productionService.CloseBatchAsync(batchId, request.ActualQuantity, userId);
                return Ok(new { message = "Batch closed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("batch/{batchId}/yield")]
        public async Task<IActionResult> GetYield(int batchId)
        {
            var yieldPercentage = await _productionService.CalculateYieldPercentageAsync(batchId);
            return Ok(new { batchId, yieldPercentage });
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
        }

        [HttpGet("batches")]
        public async Task<IActionResult> GetBatches(int page = 1, string search = "", string status = "", string shift = "")
        {
            try
            {
                var batches = await _unitOfWork.ProductionBatches.GetAllBatchesWithLotAndProductAsync();
                var searchUpper = (search ?? "").Trim().ToUpperInvariant();
                var statusFilter = (status ?? "").Trim();

                var list = new List<object>();
                foreach (var b in batches)
                {
                    // Derive display status: Planned = not started, In Progress = started, Completed = finished
                    string displayStatus = "Planned";
                    if (b.EndTimeProcessing.HasValue || (b.Status == false))
                        displayStatus = "Completed";
                    else if (b.StartTimeBatching.HasValue || b.StartTimeProcessing.HasValue)
                        displayStatus = "In Progress";

                    var batchNumber = b.Lot?.LotNumber ?? b.BatchNumber ?? string.Empty;
                    var productName = b.Lot?.Product?.ProductName ?? string.Empty;
                    var productCode = b.Lot?.Product?.ProductCode ?? string.Empty;

                    // Apply search filter
                    if (!string.IsNullOrEmpty(searchUpper) &&
                        (batchNumber?.ToUpperInvariant().Contains(searchUpper) != true) &&
                        (productName?.ToUpperInvariant().Contains(searchUpper) != true) &&
                        (productCode?.ToUpperInvariant().Contains(searchUpper) != true))
                        continue;

                    // Apply status filter
                    if (!string.IsNullOrEmpty(statusFilter) &&
                        !string.Equals(displayStatus, statusFilter, StringComparison.OrdinalIgnoreCase))
                        continue;

                    var vm = new
                    {
                        Id = b.BatchID,
                        BatchNumber = batchNumber,
                        ProductName = productName,
                        ProductCode = productCode,
                        Status = displayStatus,
                        PlannedQuantity = b.BatchWeight ?? 0m,
                        Unit = "pcs",
                        ProducedQuantity = b.PouchesProduced ?? 0,
                        ScheduledStart = b.StartTimeBatching ?? DateTime.MinValue,
                        ScheduledEnd = b.EndTimeProcessing ?? DateTime.MinValue,
                        ActualStart = b.StartTimeProcessing,
                        ActualEnd = b.EndTimeProcessing,
                        LotNumber = b.Lot?.LotNumber ?? string.Empty,
                        CreatedDate = b.CreatedAt,
                        CreatedBy = b.CreatedBy?.ToString() ?? string.Empty
                    };

                    list.Add(vm);
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
