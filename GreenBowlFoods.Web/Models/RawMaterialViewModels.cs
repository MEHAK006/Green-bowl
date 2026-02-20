namespace GreenBowlFoods.Web.Models
{
    public class RawMaterialViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Category { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }
        public decimal UnitPrice { get; set; }
        public string Supplier { get; set; }
        public string SupplierCode { get; set; }
        public DateTime ReceivedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int DaysToExpiry => ExpiryDate.HasValue ? (int)(ExpiryDate.Value - DateTime.Today).TotalDays : -1;
        public decimal ReorderLevel { get; set; }
        public string StorageLocation { get; set; }
        
        // Temperature & Storage
        public decimal? StorageTemperature { get; set; }
        public string TemperatureType { get; set; } // Ambient, Refrigerated, Frozen
        public bool IsTemperatureControlled { get; set; }
        
        // Quality & Allergens
        public bool IsOnQCHold { get; set; }
        public string QCHoldReason { get; set; }
        public DateTime? QCHoldDate { get; set; }
        public DateTime? ExpectedReleaseDate { get; set; }
        public string Allergens { get; set; } // Comma-separated
        
        // Lot & Batch Info
        public string LotNumber { get; set; }
        public string BatchNumber { get; set; }
        public string InvoiceNumber { get; set; }
        
        // Status
        public string Status { get; set; } // Available, QCHold, LowStock, Expired
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string LastModifiedBy { get; set; }
    }

    public class CreateRawMaterialViewModel
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Category { get; set; }
        public decimal InitialQuantity { get; set; }
        public string Unit { get; set; }
        public decimal UnitPrice { get; set; }
        public string Supplier { get; set; }
        public string SupplierCode { get; set; }
        public DateTime ReceivedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal ReorderLevel { get; set; }
        public string StorageLocation { get; set; }
        
        // Temperature
        public string TemperatureType { get; set; }
        public decimal? StorageTemperature { get; set; }
        
        // Allergens
        public List<string> SelectedAllergens { get; set; }
        
        // Lot/Batch
        public string LotNumber { get; set; }
        public string BatchNumber { get; set; }
        public string InvoiceNumber { get; set; }
        
        public string Notes { get; set; }
    }

    public class EditRawMaterialViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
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
        
        // Temperature
        public string TemperatureType { get; set; }
        public decimal? StorageTemperature { get; set; }
        
        // Quality
        public bool IsOnQCHold { get; set; }
        public string QCHoldReason { get; set; }
        public DateTime? ExpectedReleaseDate { get; set; }
        
        // Allergens
        public List<string> SelectedAllergens { get; set; }
        
        public string Notes { get; set; }
    }

    public class RawMaterialListViewModel
    {
        public List<RawMaterialViewModel> Materials { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        
        // Filters
        public string SearchTerm { get; set; }
        public string SelectedCategory { get; set; }
        public string SelectedSupplier { get; set; }
        public string SelectedStatus { get; set; }
        
        // Statistics
        public int LowStockCount { get; set; }
        public int ExpiringCount { get; set; }
        public int QCHoldCount { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class RawMaterialStatisticsViewModel
    {
        public int TotalMaterials { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public int LowStockCount { get; set; }
        public int ExpiringCount { get; set; }
        public int QCHoldCount { get; set; }
        public List<string> TopSuppliers { get; set; }
        public List<string> Categories { get; set; }
    }
}
