namespace GreenBowlFoods.Web.Models.ApiDtos
{
    // Production Lot
    public class CreateProductionLotRequest
    {
        public int ProductId { get; set; }
        public DateTime ProductionDate { get; set; }
    }

    public class ProductionLotResponse
    {
        public string Message { get; set; }
        public int LotId { get; set; }
        public string LotNumber { get; set; }
    }

    // Production Batch (API DTO)
    public class CreateProductionBatchApiRequest
    {
        public int LotId { get; set; }
        public int RecipeId { get; set; }
        public decimal PlannedQuantity { get; set; }
        public int EquipmentId { get; set; }
    }

    public class ProductionBatchResponse
    {
        public string Message { get; set; }
        public int BatchId { get; set; }
        public string BatchNumber { get; set; }
    }

    // Close Batch
    public class CloseBatchRequest
    {
        public decimal ActualQuantity { get; set; }
    }

    // Batch Yield
    public class BatchYieldResponse
    {
        public int BatchId { get; set; }
        public decimal YieldPercentage { get; set; }
    }

    // Record Usage
    public class RecordUsageResponse
    {
        public string Message { get; set; }
    }
}
