using System;

namespace GreenBowlFoods.Domain.Entities
{
    public class ShipmentItem
    {
        public int ShipmentItemID { get; set; }
        public int ShipmentID { get; set; }
        public int FGInventoryID { get; set; }
        public string? LotNumber { get; set; }
        public int? QuantityCases { get; set; }
        public int? QuantityPouches { get; set; }
        public int QuantityReturned { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual Shipment Shipment { get; set; } = null!;
        public virtual FinishedGoodsInventory FinishedGoodsInventory { get; set; } = null!;
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
    }
}
