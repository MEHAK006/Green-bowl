using System;
using System.Collections.Generic;

namespace GreenBowlFoods.Domain.Entities
{
    public class InboundShipment
    {
        public int InboundShipmentID { get; set; }
        public int SupplierID { get; set; }
        public DateTime ReceivingDate { get; set; }
        public string? Carrier { get; set; }
        public string? TrailerNumber { get; set; }
        public string? BOLNumber { get; set; }
        public int? PalletsUnloaded { get; set; }
        public string? SealNumber { get; set; }
        public string? SealCondition { get; set; } // OK, Damaged, Tampered, N/A
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual Supplier Supplier { get; set; } = null!;
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
        public virtual ICollection<InboundInspection> InboundInspections { get; set; } = new List<InboundInspection>();
    }
}
