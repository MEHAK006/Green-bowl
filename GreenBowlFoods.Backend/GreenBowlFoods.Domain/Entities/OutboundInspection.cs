using System;

namespace GreenBowlFoods.Domain.Entities
{
    public class OutboundInspection
    {
        public int OutboundInspectionID { get; set; }
        public int ShipmentID { get; set; }
        public DateTime InspectionDateTime { get; set; }
        public string? TrailerOdorCheck { get; set; } // OK, Not OK
        public string? TrailerDamageCheck { get; set; } // OK, Not OK
        public string? ProductCondition { get; set; } // OK, Not OK
        public string? PalletizationCheck { get; set; } // OK, Not OK
        public bool? DocumentVerified { get; set; }
        public string? InspectorInitials { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual Shipment Shipment { get; set; } = null!;
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
    }
}
