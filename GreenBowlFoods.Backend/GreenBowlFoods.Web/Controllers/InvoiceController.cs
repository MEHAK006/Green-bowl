using System;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GreenBowlFoods.Domain.Entities;
using GreenBowlFoods.Infrastructure.Repositories;
using System.Security.Claims;

namespace GreenBowlFoods.Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim?.Value, out var userId) ? userId : 0;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Sales,ViewOnly")]
        public async Task<IActionResult> GetAllInvoices()
        {
            try
            {
                var invoices = (await _unitOfWork.Invoices.GetAllAsync()).ToList();
                
                var result = invoices.Select(i => new
                {
                    invoiceId = i.InvoiceID,
                    invoiceNumber = i.InvoiceNumber,
                    orderId = i.OrderID,
                    customerId = i.CustomerID,
                    customerName = i.Customer?.CustomerName,
                    invoiceDate = i.InvoiceDate,
                    dueDate = i.DueDate,
                    subtotal = i.Subtotal,
                    taxAmount = i.TaxAmount,
                    discountAmount = i.DiscountAmount,
                    shippingCost = i.ShippingCost,
                    totalAmount = (i.Subtotal ?? 0) + (i.TaxAmount ?? 0) - i.DiscountAmount + i.ShippingCost,
                    paymentStatus = i.PaymentStatus,
                    status = i.Status
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error fetching invoices: {ex.Message}" });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Sales,ViewOnly")]
        public async Task<IActionResult> GetInvoiceById(int id)
        {
            try
            {
                var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
                if (invoice == null)
                    return NotFound(new { message = "Invoice not found" });

                var result = new
                {
                    invoiceId = invoice.InvoiceID,
                    invoiceNumber = invoice.InvoiceNumber,
                    orderId = invoice.OrderID,
                    customerId = invoice.CustomerID,
                    customerName = invoice.Customer?.CustomerName,
                    invoiceDate = invoice.InvoiceDate,
                    dueDate = invoice.DueDate,
                    subtotal = invoice.Subtotal,
                    taxAmount = invoice.TaxAmount,
                    discountAmount = invoice.DiscountAmount,
                    shippingCost = invoice.ShippingCost,
                    totalAmount = (invoice.Subtotal ?? 0) + (invoice.TaxAmount ?? 0) - invoice.DiscountAmount + invoice.ShippingCost,
                    paymentStatus = invoice.PaymentStatus,
                    status = invoice.Status,
                    createdAt = invoice.CreatedAt,
                    updatedAt = invoice.UpdatedAt
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error fetching invoice: {ex.Message}" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Sales")]
        public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.InvoiceNumber))
                    return BadRequest(new { message = "Invoice number is required" });

                if (request.OrderId <= 0)
                    return BadRequest(new { message = "Valid order ID is required" });

                // Check if order exists
                var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId);
                if (order == null)
                    return BadRequest(new { message = "Order not found" });

                var userId = GetCurrentUserId();

                var invoice = new Invoice
                {
                    InvoiceNumber = request.InvoiceNumber,
                    OrderID = request.OrderId,
                    CustomerID = order.CustomerID,
                    InvoiceDate = request.InvoiceDate ?? DateTime.UtcNow,
                    DueDate = request.DueDate,
                    Subtotal = request.Subtotal,
                    TaxAmount = request.TaxAmount,
                    DiscountAmount = request.DiscountAmount ?? 0,
                    ShippingCost = request.ShippingCost ?? 0,
                    PaymentStatus = request.PaymentStatus ?? "Unpaid",
                    CreatedBy = userId,
                    UpdatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Status = true
                };

                await _unitOfWork.Invoices.AddAsync(invoice);
                await _unitOfWork.SaveChangesAsync();

                return Ok(new
                {
                    message = "Invoice created successfully",
                    invoiceId = invoice.InvoiceID,
                    invoiceNumber = invoice.InvoiceNumber
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error creating invoice: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Sales")]
        public async Task<IActionResult> UpdateInvoice(int id, [FromBody] UpdateInvoiceRequest request)
        {
            try
            {
                var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
                if (invoice == null)
                    return NotFound(new { message = "Invoice not found" });

                var userId = GetCurrentUserId();

                if (!string.IsNullOrEmpty(request.PaymentStatus))
                    invoice.PaymentStatus = request.PaymentStatus;

                if (request.DueDate.HasValue)
                    invoice.DueDate = request.DueDate;

                if (request.DiscountAmount.HasValue)
                    invoice.DiscountAmount = request.DiscountAmount.Value;

                invoice.UpdatedBy = userId;
                invoice.UpdatedAt = DateTime.UtcNow;

                _unitOfWork.Invoices.Update(invoice);
                await _unitOfWork.SaveChangesAsync();

                return Ok(new { message = "Invoice updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error updating invoice: {ex.Message}" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteInvoice(int id)
        {
            try
            {
                var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
                if (invoice == null)
                    return NotFound(new { message = "Invoice not found" });

                _unitOfWork.Invoices.Remove(invoice);
                await _unitOfWork.SaveChangesAsync();

                return Ok(new { message = "Invoice deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error deleting invoice: {ex.Message}" });
            }
        }

        [HttpGet("by-order/{orderId}")]
        [Authorize(Roles = "Admin,Sales,ViewOnly")]
        public async Task<IActionResult> GetInvoicesByOrder(int orderId)
        {
            try
            {
                var invoices = (await _unitOfWork.Invoices.GetAllAsync())
                    .Where(i => i.OrderID == orderId)
                    .ToList();

                var result = invoices.Select(i => new
                {
                    invoiceId = i.InvoiceID,
                    invoiceNumber = i.InvoiceNumber,
                    invoiceDate = i.InvoiceDate,
                    paymentStatus = i.PaymentStatus,
                    totalAmount = (i.Subtotal ?? 0) + (i.TaxAmount ?? 0) - i.DiscountAmount + i.ShippingCost
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error fetching invoices: {ex.Message}" });
            }
        }
    }

    // Request DTOs
    public class CreateInvoiceRequest
    {
        public int OrderId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? ShippingCost { get; set; }
        public string? PaymentStatus { get; set; }
    }

    public class UpdateInvoiceRequest
    {
        public string? PaymentStatus { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? DiscountAmount { get; set; }
    }
}
