using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GreenBowlFoods.Application.Services;
using GreenBowlFoods.Infrastructure.Data;
using GreenBowlFoods.Infrastructure.Repositories;
using System.Security.Claims;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ShipmentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ShippingService _shippingService;
        private readonly GreenBowlDbContext _context;

        public ShipmentController(IUnitOfWork unitOfWork, ShippingService shippingService, GreenBowlDbContext context)
        {
            _unitOfWork = unitOfWork;
            _shippingService = shippingService;
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim?.Value, out var userId) ? userId : 0;
        }

        /// <summary>Get all outbound shipments</summary>
        [HttpGet]
        [Route("outbound")]
        [Authorize(Roles = "Admin,Sales,Warehouse,ViewOnly")]
        public async Task<IActionResult> GetOutboundShipments()
        {
            try
            {
                var shipments = await _context.Shipments
                    .Where(s => s.Status)
                    .Include(s => s.Customer)
                    .Include(s => s.Order)
                    .OrderByDescending(s => s.ShipmentDate)
                    .ToListAsync();

                var result = shipments.Select(s => new
                {
                    shipmentId = s.ShipmentID,
                    orderId = s.OrderID,
                    customerId = s.CustomerID,
                    customerName = s.Customer?.CustomerName,
                    shipmentDate = s.ShipmentDate,
                    carrier = s.Carrier,
                    driverName = s.DriverName,
                    trailerNumber = s.TrailerNumber,
                    bolNumber = s.BOLNumber,
                    palletsLoaded = s.PalletsLoaded,
                    sealNumber = s.SealNumber,
                    shipmentStatus = s.ShipmentStatus,
                    createdAt = s.CreatedAt
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error fetching shipments: {ex.Message}" });
            }
        }

        /// <summary>Get shipment by ID</summary>
        [HttpGet]
        [Route("outbound/{id}")]
        [Authorize(Roles = "Admin,Sales,Warehouse,ViewOnly")]
        public async Task<IActionResult> GetOutboundShipmentById(int id)
        {
            try
            {
                var shipment = await _context.Shipments
                    .Include(s => s.Customer)
                    .Include(s => s.Order)
                    .Include(s => s.ShipmentItems)
                    .FirstOrDefaultAsync(s => s.ShipmentID == id && s.Status);

                if (shipment == null)
                    return NotFound(new { message = "Shipment not found" });

                var result = new
                {
                    shipmentId = shipment.ShipmentID,
                    orderId = shipment.OrderID,
                    customerId = shipment.CustomerID,
                    customerName = shipment.Customer?.CustomerName,
                    shipmentDate = shipment.ShipmentDate,
                    carrier = shipment.Carrier,
                    driverName = shipment.DriverName,
                    trailerNumber = shipment.TrailerNumber,
                    plateNumber = shipment.PlateNumber,
                    bolNumber = shipment.BOLNumber,
                    palletsLoaded = shipment.PalletsLoaded,
                    sealNumber = shipment.SealNumber,
                    shipmentStatus = shipment.ShipmentStatus,
                    items = shipment.ShipmentItems?.Select(i => new
                    {
                        shipmentItemId = i.ShipmentItemID,
                        lotNumber = i.LotNumber,
                        quantityCases = i.QuantityCases,
                        quantityPouches = i.QuantityPouches
                    }),
                    createdAt = shipment.CreatedAt
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error fetching shipment: {ex.Message}" });
            }
        }

        /// <summary>Create a new outbound shipment</summary>
        [HttpPost]
        [Route("outbound")]
        [Authorize(Roles = "Admin,Sales,Warehouse")]
        public async Task<IActionResult> CreateOutboundShipment([FromBody] CreateShipmentRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Carrier))
                    return BadRequest(new { message = "Carrier is required" });

                var userId = GetCurrentUserId();
                var shipment = await _shippingService.CreateShipmentAsync(
                    request.OrderId,
                    request.CustomerId,
                    request.Carrier,
                    request.DriverName,
                    request.TrailerNumber,
                    request.PlateNumber,
                    request.BOLNumber,
                    userId);

                return Ok(new
                {
                    message = "Shipment created successfully",
                    shipmentId = shipment.ShipmentID
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Get all inbound shipments</summary>
        [HttpGet]
        [Route("inbound")]
        [Authorize(Roles = "Admin,Warehouse,ViewOnly")]
        public async Task<IActionResult> GetInboundShipments()
        {
            try
            {
                var shipments = await _context.InboundShipments
                    .Where(s => s.Status)
                    .Include(s => s.Supplier)
                    .OrderByDescending(s => s.ReceivingDate)
                    .ToListAsync();

                var result = shipments.Select(s => new
                {
                    inboundShipmentId = s.InboundShipmentID,
                    supplierId = s.SupplierID,
                    supplierName = s.Supplier?.SupplierName,
                    receivingDate = s.ReceivingDate,
                    carrier = s.Carrier,
                    trailerNumber = s.TrailerNumber,
                    bolNumber = s.BOLNumber,
                    palletsUnloaded = s.PalletsUnloaded,
                    sealNumber = s.SealNumber,
                    sealCondition = s.SealCondition,
                    createdAt = s.CreatedAt
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error fetching inbound shipments: {ex.Message}" });
            }
        }

        /// <summary>Get inbound shipment by ID</summary>
        [HttpGet]
        [Route("inbound/{id}")]
        [Authorize(Roles = "Admin,Warehouse,ViewOnly")]
        public async Task<IActionResult> GetInboundShipmentById(int id)
        {
            try
            {
                var shipment = await _context.InboundShipments
                    .Include(s => s.Supplier)
                    .FirstOrDefaultAsync(s => s.InboundShipmentID == id && s.Status);

                if (shipment == null)
                    return NotFound(new { message = "Inbound shipment not found" });

                var result = new
                {
                    inboundShipmentId = shipment.InboundShipmentID,
                    supplierId = shipment.SupplierID,
                    supplierName = shipment.Supplier?.SupplierName,
                    receivingDate = shipment.ReceivingDate,
                    carrier = shipment.Carrier,
                    trailerNumber = shipment.TrailerNumber,
                    bolNumber = shipment.BOLNumber,
                    palletsUnloaded = shipment.PalletsUnloaded,
                    sealNumber = shipment.SealNumber,
                    sealCondition = shipment.SealCondition,
                    createdAt = shipment.CreatedAt
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error fetching inbound shipment: {ex.Message}" });
            }
        }
    }

    public class CreateShipmentRequest
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string Carrier { get; set; } = string.Empty;
        public string? DriverName { get; set; }
        public string? TrailerNumber { get; set; }
        public string? PlateNumber { get; set; }
        public string? BOLNumber { get; set; }
    }
}
