namespace GreenBowlFoods.Web.Models.ApiDtos
{
    // Forward Trace
    public class ForwardTraceResponse
    {
        public string TraceType { get; set; }
        public string SourceLotNumber { get; set; }
        public string SourceType { get; set; }
        public string MaterialName { get; set; }
        public DateTime ReceivedDate { get; set; }
        public List<BatchTraceResponse> Batches { get; set; }
    }

    public class BatchTraceResponse
    {
        public string BatchNumber { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<FinishedGoodResponse> FinishedGoods { get; set; }
        public List<ShipmentTraceResponse> Shipments { get; set; }
    }

    public class FinishedGoodResponse
    {
        public string LotNumber { get; set; }
        public decimal QuantityProduced { get; set; }
        public DateTime ProductionDate { get; set; }
    }

    public class ShipmentTraceResponse
    {
        public string ShipmentNumber { get; set; }
        public DateTime ShipmentDate { get; set; }
        public string Carrier { get; set; }
        public string TrackingNumber { get; set; }
        public string Status { get; set; }
    }

    // Backward Trace
    public class BackwardTraceResponse
    {
        public string TraceType { get; set; }
        public string SourceLotNumber { get; set; }
        public ProductionBatchTraceResponse ProductionBatch { get; set; }
        public List<RawMaterialTraceResponse> RawMaterials { get; set; }
    }

    public class ProductionBatchTraceResponse
    {
        public string BatchNumber { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class RawMaterialTraceResponse
    {
        public string MaterialName { get; set; }
        public string InventoryLotNumber { get; set; }
        public decimal QuantityUsed { get; set; }
        public DateTime UsedDate { get; set; }
        public InventoryDetailsResponse InventoryDetails { get; set; }
    }

    public class InventoryDetailsResponse
    {
        public int SupplierId { get; set; }
        public DateTime ReceivedDate { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
