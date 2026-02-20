using System;

namespace GreenBowlFoods.Domain.Entities
{
    public class EquipmentInspection
    {
        public int InspectionID { get; set; }
        public int BatchID { get; set; }
        public int EquipmentID { get; set; }
        public string? CIPCOPStatus { get; set; } // OK, Not OK
        public string? FunctionCondition { get; set; } // OK, Not OK
        public string? HygieneCondition { get; set; } // OK, Not OK
        public string? InspectorInitials { get; set; }
        public string? Comments { get; set; }
        public DateTime InspectionDateTime { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual ProductionBatch ProductionBatch { get; set; } = null!;
        public virtual Equipment Equipment { get; set; } = null!;
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
    }
}
