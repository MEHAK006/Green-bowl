using System;

namespace GreenBowlFoods.Domain.Entities
{
    public class InboundInspection
    {
        public int InboundInspectionID { get; set; }
        public int InboundShipmentID { get; set; }
        public DateTime InspectionDateTime { get; set; }
        public string? OdorCheck { get; set; } // OK, Not OK
        public string? TrailerDamage { get; set; } // OK, Not OK
        public string? ContainerCondition { get; set; } // OK, Not OK
        public string? TemperatureType { get; set; } // Ambient, Refrigerated, Frozen
        public decimal? TemperatureRecorded { get; set; }
        public bool? TemperatureInRange { get; set; }
        public bool? DocumentVerified { get; set; }
        public bool QCHold { get; set; } = false;
        public string? InspectorInitials { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual InboundShipment InboundShipment { get; set; } = null!;
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
    }
}
