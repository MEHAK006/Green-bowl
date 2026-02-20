using System.Collections.Generic;
using System.Threading.Tasks;

namespace GreenBowlFoods.Web.Services
{
    public interface IShipmentApiService
    {
        Task<List<OutboundShipmentDto>> GetOutboundShipmentsAsync(string token);
        Task<OutboundShipmentDetailDto?> GetOutboundShipmentByIdAsync(int id, string token);
        Task<List<InboundShipmentDto>> GetInboundShipmentsAsync(string token);
        Task<InboundShipmentDetailDto?> GetInboundShipmentByIdAsync(int id, string token);
    }

    public class OutboundShipmentDto
    {
        public int ShipmentId { get; set; }
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string ShipmentDate { get; set; } = string.Empty;
        public string? Carrier { get; set; }
        public string? DriverName { get; set; }
        public string? TrailerNumber { get; set; }
        public string? BOLNumber { get; set; }
        public int? PalletsLoaded { get; set; }
        public string? SealNumber { get; set; }
        public string? ShipmentStatus { get; set; }
    }

    public class OutboundShipmentDetailDto : OutboundShipmentDto
    {
        public List<ShipmentItemDto>? Items { get; set; }
    }

    public class ShipmentItemDto
    {
        public int ShipmentItemId { get; set; }
        public string? LotNumber { get; set; }
        public int? QuantityCases { get; set; }
        public int? QuantityPouches { get; set; }
    }

    public class InboundShipmentDto
    {
        public int InboundShipmentId { get; set; }
        public int SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public string ReceivingDate { get; set; } = string.Empty;
        public string? Carrier { get; set; }
        public string? TrailerNumber { get; set; }
        public string? BOLNumber { get; set; }
        public int? PalletsUnloaded { get; set; }
        public string? SealNumber { get; set; }
        public string? SealCondition { get; set; }
    }

    public class InboundShipmentDetailDto : InboundShipmentDto { }
}
