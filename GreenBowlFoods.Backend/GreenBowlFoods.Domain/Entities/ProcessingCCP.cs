using System;

namespace GreenBowlFoods.Domain.Entities
{
    public class ProcessingCCP
    {
        public int CCPID { get; set; }
        public int BatchID { get; set; }
        public bool AutoclaveAlarm { get; set; } = false;
        public string? AlarmReason { get; set; }
        public string? CorrectionAction { get; set; }
        public int TotalRejectedPouches { get; set; } = 0;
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
