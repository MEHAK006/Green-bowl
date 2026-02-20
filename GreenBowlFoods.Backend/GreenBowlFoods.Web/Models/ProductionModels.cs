using System;

namespace GreenBowlFoods.Web.Models
{
    public class CreateLotRequest
    {
        public int ProductId { get; set; }
        public DateTime ProductionDate { get; set; }
    }

    public class CreateBatchRequest
    {
        public int LotId { get; set; }
        public int RecipeId { get; set; }
        public decimal PlannedQuantity { get; set; }
        public int? EquipmentId { get; set; }
    }

    public class CloseBatchRequest
    {
        public decimal ActualQuantity { get; set; }
    }
}
