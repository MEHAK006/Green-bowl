using System;

namespace GreenBowlFoods.Domain.Entities
{
    public class XRayCheck
    {
        public int XRayCheckID { get; set; }
        public int BatchID { get; set; }
        public DateTime CheckTime { get; set; }
        public char? Indicator_1_2mm { get; set; } // Y, N
        public char? Indicator_1_5mm { get; set; } // Y, N
        public char? Indicator_2_0mm { get; set; } // Y, N
        public int RejectedPouches { get; set; } = 0;
        public string? QAInitials { get; set; }
        public string? DeviationNotes { get; set; }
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
