using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenBowlFoods.Application.Services;
using GreenBowlFoods.Infrastructure.Data;
using GreenBowlFoods.Web.Models;
using System.Security.Claims;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class QualityController : ControllerBase
    {
        private readonly QualityService _qualityService;
        private readonly GreenBowlDbContext _context;

        public QualityController(QualityService qualityService, GreenBowlDbContext context)
        {
            _qualityService = qualityService;
            _context = context;
        }

        [HttpGet("tests")]
        [Authorize(Roles = "Admin,QA,ProductionSupervisor,ViewOnly")]
        public async Task<IActionResult> GetQualityTests(int page = 1, string search = "", string status = "")
        {
            try
            {
                IQueryable<GreenBowlFoods.Domain.Entities.QualityTest> query = _context.QualityTests
                    .Include(t => t.ProductionBatch)
                        .ThenInclude(b => b.Lot)
                            .ThenInclude(l => l!.Product)
                    .Where(t => t.Status);

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var searchUpper = search.Trim().ToUpperInvariant();
                    query = query.Where(t =>
                        (t.TestType != null && t.TestType.ToUpper().Contains(searchUpper)) ||
                        (t.TestResult != null && t.TestResult.ToUpper().Contains(searchUpper)) ||
                        (t.ProductionBatch != null && t.ProductionBatch.Lot != null && t.ProductionBatch.Lot.LotNumber != null &&
                         t.ProductionBatch.Lot.LotNumber.ToUpper().Contains(searchUpper)) ||
                        (t.ProductionBatch != null && t.ProductionBatch.Lot != null && t.ProductionBatch.Lot.Product != null &&
                         t.ProductionBatch.Lot.Product.ProductName != null &&
                         t.ProductionBatch.Lot.Product.ProductName.ToUpper().Contains(searchUpper)));
                }

                if (!string.IsNullOrWhiteSpace(status))
                {
                    var statusUpper = status.Trim().ToUpperInvariant();
                    query = query.Where(t => t.TestResult != null && t.TestResult.ToUpper() == statusUpper);
                }

                var tests = await query
                    .OrderByDescending(t => t.TestDate)
                    .ToListAsync();

                var list = tests.Select(t => new
                {
                    Id = t.TestID,
                    BatchNumber = t.ProductionBatch?.Lot?.LotNumber ?? string.Empty,
                    ProductName = t.ProductionBatch?.Lot?.Product?.ProductName ?? string.Empty,
                    TestStatus = t.TestResult ?? "Pending",
                    OverallResult = t.TestResult ?? "Pending",
                    MicrobialTestDate = t.TestDate,
                    MicrobialStatus = t.TestResult ?? "Pending",
                    QCComments = t.Comments,
                    ApprovedBy = t.TesterInitials
                }).ToList();

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error fetching quality tests: {ex.Message}" });
            }
        }

        [HttpPost("xray")]
        [Authorize(Roles = "Admin,QA")]
        public async Task<IActionResult> AddXRayCheck([FromBody] XRayCheckRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var xrayCheck = await _qualityService.AddXRayCheckAsync(
                    request.BatchId,
                    request.Result,
                    request.RejectionReason,
                    request.RejectedUnits,
                    request.DetectedContaminant,
                    userId);

                return Ok(new { message = "X-Ray check recorded", xrayCheckId = xrayCheck.XRayCheckID });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("ccp")]
        [Authorize(Roles = "Admin,QA,ProductionSupervisor")]
        public async Task<IActionResult> AddCCPRecord([FromBody] CCPRecordRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var ccp = await _qualityService.AddCCPRecordAsync(
                    request.BatchId,
                    request.CCPPoint,
                    request.Temperature,
                    request.CriticalLimit,
                    request.Status,
                    request.CorrectiveAction,
                    userId);

                return Ok(new { message = "CCP record added", ccpId = ccp.CCPID });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("test")]
        [Authorize(Roles = "Admin,QA")]
        public async Task<IActionResult> AddQualityTest([FromBody] QualityTestRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var test = await _qualityService.AddQualityTestAsync(
                    request.BatchId,
                    request.InventoryId,
                    request.TestType,
                    request.TestName,
                    request.Result,
                    request.TestValue,
                    request.AcceptanceCriteria,
                    userId);

                return Ok(new { message = "Quality test recorded", testId = test.TestID });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("batch/{batchId}/hold")]
        [Authorize(Roles = "Admin,QA")]
        public async Task<IActionResult> TriggerQualityHold(int batchId, [FromBody] QualityHoldRequest request)
        {
            var userId = GetCurrentUserId();
            await _qualityService.TriggerQualityHoldAsync(batchId, request.Reason, userId);
            return Ok(new { message = "Quality hold triggered" });
        }

        [HttpPost("batch/{batchId}/release")]
        [Authorize(Roles = "Admin,QA")]
        public async Task<IActionResult> ReleaseQualityHold(int batchId, [FromBody] QualityReleaseRequest request)
        {
            var userId = GetCurrentUserId();
            await _qualityService.ReleaseQualityHoldAsync(batchId, request.Approved, userId);
            return Ok(new { message = "Quality hold released" });
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
        }
    }
}
