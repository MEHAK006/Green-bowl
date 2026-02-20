namespace GreenBowlFoods.Web.Models
{
    public class XRayCheckRequest
    {
        public int BatchId { get; set; }
        public string Result { get; set; } = string.Empty;
        public string? RejectionReason { get; set; }
        public int? RejectedUnits { get; set; }
        public string? DetectedContaminant { get; set; }
    }

    public class CCPRecordRequest
    {
        public int BatchId { get; set; }
        public string CCPPoint { get; set; } = string.Empty;
        public decimal? Temperature { get; set; }
        public decimal? CriticalLimit { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? CorrectiveAction { get; set; }
    }

    public class QualityTestRequest
    {
        public int? BatchId { get; set; }
        public int? InventoryId { get; set; }
        public string TestType { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
        public string? TestValue { get; set; }
        public string? AcceptanceCriteria { get; set; }
    }

    public class QualityHoldRequest
    {
        public string Reason { get; set; } = string.Empty;
    }

    public class QualityReleaseRequest
    {
        public bool Approved { get; set; }
    }
}
