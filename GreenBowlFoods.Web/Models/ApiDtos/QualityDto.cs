namespace GreenBowlFoods.Web.Models.ApiDtos
{
    // X-Ray Check
    public class AddXRayCheckRequest
    {
        public int BatchId { get; set; }
        public string Result { get; set; }
        public string RejectionReason { get; set; }
        public int RejectedUnits { get; set; }
        public string DetectedContaminant { get; set; }
    }

    public class XRayCheckResponse
    {
        public string Message { get; set; }
        public int XrayCheckId { get; set; }
    }

    // CCP Record
    public class AddCCPRecordRequest
    {
        public int BatchId { get; set; }
        public string CCPPoint { get; set; }
        public decimal Temperature { get; set; }
        public decimal CriticalLimit { get; set; }
        public string Status { get; set; }
        public string CorrectiveAction { get; set; }
    }

    public class CCPRecordResponse
    {
        public string Message { get; set; }
        public int CCPId { get; set; }
    }

    // Quality Test
    public class AddQualityTestRequest
    {
        public int BatchId { get; set; }
        public int? InventoryId { get; set; }
        public string TestType { get; set; }
        public string TestName { get; set; }
        public string Result { get; set; }
        public string TestValue { get; set; }
        public string AcceptanceCriteria { get; set; }
    }

    public class QualityTestResponse
    {
        public string Message { get; set; }
        public int TestId { get; set; }
    }

    // Quality Hold
    public class QualityHoldRequest
    {
        public string Reason { get; set; }
    }

    public class QualityHoldResponse
    {
        public string Message { get; set; }
    }

    // Quality Release
    public class QualityReleaseRequest
    {
        public bool Approved { get; set; }
    }

    public class QualityReleaseResponse
    {
        public string Message { get; set; }
    }
}
