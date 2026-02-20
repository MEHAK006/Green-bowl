using GreenBowlFoods.Web.Models.ApiDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GreenBowlFoods.Web.Services
{
    public interface IInvoiceApiService
    {
        Task<List<InvoiceDto>> GetAllInvoicesAsync(string token);
        Task<InvoiceDto?> GetInvoiceByIdAsync(int id, string token);
        Task<ApiResponse> CreateInvoiceAsync(CreateInvoiceRequest request, string token);
        Task<ApiResponse> UpdateInvoiceAsync(int id, UpdateInvoiceRequest request, string token);
        Task<ApiResponse> DeleteInvoiceAsync(int id, string token);
        Task<List<InvoiceDto>> GetInvoicesByOrderAsync(int orderId, string token);
    }

    public class InvoiceDto
    {
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = "Unpaid";
        public bool Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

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

    public class ApiResponse
    {
        public string Message { get; set; } = string.Empty;
        public int? InvoiceId { get; set; }
        public string? InvoiceNumber { get; set; }
    }
}
