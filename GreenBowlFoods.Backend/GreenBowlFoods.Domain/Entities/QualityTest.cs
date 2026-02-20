using System;

namespace GreenBowlFoods.Domain.Entities
{
    public class QualityTest
    {
        public int TestID { get; set; }
        public int BatchID { get; set; }
        public string? TestType { get; set; } // Bulging Test, Visual Inspection, Gluten Test, Allergen Test, Microbiological, Other
        public string? TestResult { get; set; } // Pass, Fail, Pending
        public DateTime TestDate { get; set; }
        public string? TesterInitials { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual ProductionBatch ProductionBatch { get; set; } = null!;
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
    }
}
