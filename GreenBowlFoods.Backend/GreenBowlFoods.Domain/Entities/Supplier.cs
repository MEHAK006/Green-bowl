using System;
using System.Collections.Generic;

namespace GreenBowlFoods.Domain.Entities
{
    public class Supplier
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Country { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
        public virtual ICollection<RawMaterialInventory> RawMaterialInventories { get; set; } = new List<RawMaterialInventory>();
        public virtual ICollection<InboundShipment> InboundShipments { get; set; } = new List<InboundShipment>();
    }
}
