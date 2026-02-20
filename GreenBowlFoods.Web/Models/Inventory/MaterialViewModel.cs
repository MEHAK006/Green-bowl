namespace GreenBowlFoods.Web.Models.Inventory
{
    public class MaterialViewModel
    {
        public int MaterialId { get; set; }
        public int? InventoryId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public string MaterialCode { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string LotNumber { get; set; } = string.Empty;
        public DateTime? ExpiryDate { get; set; }
        public string StorageLocation { get; set; } = string.Empty;
        public string TemperatureType { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public decimal ReorderLevel { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
    }
}
