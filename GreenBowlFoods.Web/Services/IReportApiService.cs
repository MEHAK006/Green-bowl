using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GreenBowlFoods.Web.Services
{
    public interface IReportApiService
    {
        Task<SalesReportResponse?> GetSalesReportAsync(string token, DateTime? startDate = null, DateTime? endDate = null);
        Task<ProductionReportResponse?> GetProductionReportAsync(string token, DateTime? startDate = null, DateTime? endDate = null);
        Task<ShipmentReportResponse?> GetShipmentReportAsync(string token, DateTime? startDate = null, DateTime? endDate = null);
    }

    public class SalesReportResponse
    {
        public SalesReportSummary Summary { get; set; } = new();
        public List<SalesReportItem> Items { get; set; } = new();
    }

    public class SalesReportSummary
    {
        public int TotalInvoices { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AverageAmount { get; set; }
    }

    public class SalesReportItem
    {
        public int InvoiceId { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? CustomerName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string? PaymentStatus { get; set; }
    }

    public class ProductionReportResponse
    {
        public ProductionReportSummary Summary { get; set; } = new();
        public List<ProductionReportItem> Items { get; set; } = new();
    }

    public class ProductionReportSummary
    {
        public int TotalBatches { get; set; }
        public decimal TotalPlannedQuantity { get; set; }
        public decimal TotalProducedQuantity { get; set; }
        public decimal YieldPercentage { get; set; }
    }

    public class ProductionReportItem
    {
        public int BatchId { get; set; }
        public string? BatchNumber { get; set; }
        public string? ProductName { get; set; }
        public decimal? PlannedQuantity { get; set; }
        public int? PouchesProduced { get; set; }
        public int? CasesProduced { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? Status { get; set; }
    }

    public class ShipmentReportResponse
    {
        public ShipmentReportSummary Summary { get; set; } = new();
        public List<ShipmentReportItem> Items { get; set; } = new();
    }

    public class ShipmentReportSummary
    {
        public int TotalShipments { get; set; }
        public int Pending { get; set; }
        public int InTransit { get; set; }
        public int Delivered { get; set; }
    }

    public class ShipmentReportItem
    {
        public int ShipmentId { get; set; }
        public int OrderId { get; set; }
        public string? CustomerName { get; set; }
        public DateTime ShipmentDate { get; set; }
        public string? Carrier { get; set; }
        public string? ShipmentStatus { get; set; }
    }
}
