using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenBowlFoods.Infrastructure.Data;


namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly GreenBowlDbContext _context;

        public ReportController(GreenBowlDbContext context)
        {
            _context = context;
        }

        /// <summary>Sales report - invoices by date range</summary>
        [HttpGet]
        [Route("sales")]
        [Authorize(Roles = "Admin,Sales,ViewOnly")]
        public async Task<IActionResult> GetSalesReport(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                var query = _context.Invoices.Where(i => i.Status);

                if (startDate.HasValue)
                    query = query.Where(i => i.InvoiceDate >= startDate.Value);
                if (endDate.HasValue)
                    query = query.Where(i => i.InvoiceDate <= endDate.Value);

                var invoices = await query
                    .Include(i => i.Order)
                    .Include(i => i.Customer)
                    .OrderByDescending(i => i.InvoiceDate)
                    .ToListAsync();

                var summary = new
                {
                    totalInvoices = invoices.Count,
                    totalAmount = invoices.Sum(i => (i.Subtotal ?? 0) + (i.TaxAmount ?? 0) - i.DiscountAmount + i.ShippingCost),
                    averageAmount = invoices.Any() ? invoices.Average(i => (i.Subtotal ?? 0) + (i.TaxAmount ?? 0) - i.DiscountAmount + i.ShippingCost) : 0
                };

                var items = invoices.Select(i => new
                {
                    invoiceId = i.InvoiceID,
                    invoiceNumber = i.InvoiceNumber,
                    customerName = i.Customer?.CustomerName,
                    invoiceDate = i.InvoiceDate,
                    totalAmount = (i.Subtotal ?? 0) + (i.TaxAmount ?? 0) - i.DiscountAmount + i.ShippingCost,
                    paymentStatus = i.PaymentStatus
                }).ToList();

                return Ok(new { summary, items });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error generating sales report: {ex.Message}" });
            }
        }

        /// <summary>Production report - batches and yield</summary>
        [HttpGet]
        [Route("production")]
        [Authorize(Roles = "Admin,ProductionSupervisor,ViewOnly")]
        public async Task<IActionResult> GetProductionReport(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                IQueryable<GreenBowlFoods.Domain.Entities.ProductionBatch> query = _context.ProductionBatches
                    .Include(b => b.Lot)
                        .ThenInclude(l => l!.Product)
                    .Include(b => b.Recipe)
                    .Where(b => b.Status == true);

                if (startDate.HasValue)
                    query = query.Where(b => (b.StartTimeBatching ?? b.CreatedAt) >= startDate.Value);
                if (endDate.HasValue)
                    query = query.Where(b => (b.StartTimeBatching ?? b.CreatedAt) <= endDate.Value);

                var batches = await query.OrderByDescending(b => b.StartTimeBatching ?? b.CreatedAt).ToListAsync();

                var totalPlanned = batches.Sum(b => b.BatchWeight ?? 0);
                var totalProduced = batches.Sum(b => (b.PouchesProduced ?? 0) + (b.CasesProduced ?? 0) * 12); // approximate
                var yield = totalPlanned > 0 ? Math.Round((decimal)totalProduced / (decimal)totalPlanned * 100, 2) : 0;

                var summary = new
                {
                    totalBatches = batches.Count,
                    totalPlannedQuantity = totalPlanned,
                    totalProducedQuantity = totalProduced,
                    yieldPercentage = yield
                };

                var items = batches.Select(b => new
                {
                    batchId = b.BatchID,
                    batchNumber = b.BatchNumber ?? b.Lot?.LotNumber,
                    productName = b.Lot?.Product?.ProductName,
                    plannedQuantity = b.BatchWeight,
                    pouchesProduced = b.PouchesProduced,
                    casesProduced = b.CasesProduced,
                    startTime = b.StartTimeBatching ?? b.CreatedAt,
                    endTime = b.EndTimeProcessing,
                    status = "Completed"
                }).ToList();

                return Ok(new { summary, items });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error generating production report: {ex.Message}" });
            }
        }

        /// <summary>Shipment report - outbound shipments</summary>
        [HttpGet]
        [Route("shipment")]
        [Authorize(Roles = "Admin,Sales,Warehouse,ViewOnly")]
        public async Task<IActionResult> GetShipmentReport(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                IQueryable<GreenBowlFoods.Domain.Entities.Shipment> query = _context.Shipments
                    .Include(s => s.Customer)
                    .Include(s => s.Order)
                    .Where(s => s.Status);

                if (startDate.HasValue)
                    query = query.Where(s => s.ShipmentDate >= startDate.Value);
                if (endDate.HasValue)
                    query = query.Where(s => s.ShipmentDate <= endDate.Value);

                var shipments = await query.OrderByDescending(s => s.ShipmentDate).ToListAsync();

                var byStatus = shipments.GroupBy(s => s.ShipmentStatus ?? "Unknown")
                    .Select(g => new { status = g.Key, count = g.Count() })
                    .ToList();

                var summary = new
                {
                    totalShipments = shipments.Count,
                    pending = shipments.Count(s => string.Equals(s.ShipmentStatus, "PENDING", StringComparison.OrdinalIgnoreCase)),
                    inTransit = shipments.Count(s => string.Equals(s.ShipmentStatus, "IN_TRANSIT", StringComparison.OrdinalIgnoreCase) || string.Equals(s.ShipmentStatus, "In Transit", StringComparison.OrdinalIgnoreCase)),
                    delivered = shipments.Count(s => string.Equals(s.ShipmentStatus, "DELIVERED", StringComparison.OrdinalIgnoreCase) || string.Equals(s.ShipmentStatus, "Delivered", StringComparison.OrdinalIgnoreCase)),
                    byStatus
                };

                var items = shipments.Select(s => new
                {
                    shipmentId = s.ShipmentID,
                    orderId = s.OrderID,
                    customerName = s.Customer?.CustomerName,
                    shipmentDate = s.ShipmentDate,
                    carrier = s.Carrier,
                    shipmentStatus = s.ShipmentStatus
                }).ToList();

                return Ok(new { summary, items });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error generating shipment report: {ex.Message}" });
            }
        }
    }
}
