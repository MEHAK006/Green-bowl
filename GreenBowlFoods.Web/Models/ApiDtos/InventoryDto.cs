namespace GreenBowlFoods.Web.Models.ApiDtos
{
    // Inventory Receive Request/Response
    public class ReceiveInventoryRequest
    {
        public int MaterialId { get; set; }
        public int InboundShipmentId { get; set; }
        public string LotNumber { get; set; }
        public decimal Quantity { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime ManufactureDate { get; set; }
        public decimal ReceivedTemperature { get; set; }
        public string StorageLocation { get; set; }
    }

    public class InventoryResponse
    {
        public int InventoryId { get; set; }
        public int MaterialId { get; set; }
        public string LotNumber { get; set; }
        public decimal QuantityAvailable { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime ManufactureDate { get; set; }
        public string StorageLocation { get; set; }
        public int QCStatus { get; set; }
    }

    // Low Stock Items
    public class LowStockItemResponse
    {
        public int InventoryId { get; set; }
        public int MaterialId { get; set; }
        public MaterialResponse Material { get; set; }
        public decimal QuantityAvailable { get; set; }
        public string LotNumber { get; set; }
    }

    public class MaterialResponse
    {
        public int MaterialId { get; set; }
        public string Name { get; set; }
        public decimal ReorderLevel { get; set; }
        public string Unit { get; set; }
    }

    // Expiring Items
    public class ExpiringItemResponse
    {
        public int InventoryId { get; set; }
        public int MaterialId { get; set; }
        public MaterialResponse Material { get; set; }
        public DateTime ExpiryDate { get; set; }
        public decimal QuantityAvailable { get; set; }
        public string LotNumber { get; set; }
    }

    // Create Raw Material Request (for raw material creation flow)
    public class CreateRawMaterialRequest
    {
        public string MaterialName { get; set; }
        public string MaterialCode { get; set; }
        public string Category { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
        public decimal UnitPrice { get; set; }
        public string Supplier { get; set; }
        public string SupplierCode { get; set; }
        public DateTime ReceivedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal ReorderLevel { get; set; }
        public string StorageLocation { get; set; }
        public decimal? StorageTemperature { get; set; }
        public string TemperatureType { get; set; }
        public string BatchNumber { get; set; }
        public string LotNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public string Allergens { get; set; }
        public string Notes { get; set; }
        public string ReceivedBy { get; set; }
    }

    // Update Material Request
    public class UpdateMaterialRequest
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Category { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
        public decimal UnitPrice { get; set; }
        public string Supplier { get; set; }
        public string SupplierCode { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal ReorderLevel { get; set; }
        public string StorageLocation { get; set; }
        public string TemperatureType { get; set; }
        public decimal? StorageTemperature { get; set; }
        public string Notes { get; set; }
        public bool IsOnQCHold { get; set; }
        public string QCHoldReason { get; set; }
        public DateTime? ExpectedReleaseDate { get; set; }
        public string ModifiedBy { get; set; }
    }

    // QC Hold Request/Response
    public class QCHoldRequest
    {
        public string Remarks { get; set; }
    }

    public class QCReleaseRequest
    {
        public bool Approved { get; set; }
    }

    // Available Quantity
    public class AvailableQuantityResponse
    {
        public int MaterialId { get; set; }
        public decimal AvailableQuantity { get; set; }
    }
}
