using System;

namespace GreenBowlFoods.Web.Models
{
    public class ReceiveInventoryRequest
    {
        public int MaterialId { get; set; }
        public int InboundShipmentId { get; set; }
        public string LotNumber { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public decimal? ReceivedTemperature { get; set; }
        public string StorageLocation { get; set; } = string.Empty;
    }

    public class QCHoldRequest
    {
        public string Remarks { get; set; } = string.Empty;
    }

    public class QCReleaseRequest
    {
        public bool Approved { get; set; }
    }
}
