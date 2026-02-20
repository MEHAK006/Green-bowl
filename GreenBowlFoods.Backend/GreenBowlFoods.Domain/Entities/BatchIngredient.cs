using System;

namespace GreenBowlFoods.Domain.Entities
{
    public class BatchIngredient
    {
        public int BatchIngredientID { get; set; }
        public int BatchID { get; set; }
        public int InventoryID { get; set; }
        public decimal QuantityUsed { get; set; }
        public bool? HygieneCheck { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual ProductionBatch ProductionBatch { get; set; } = null!;
        public virtual RawMaterialInventory Inventory { get; set; } = null!;
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
    }
}
