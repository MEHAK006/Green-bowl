namespace GreenBowlFoods.Web.Models.Inventory
{
    public class UpdateMaterialRequest
    {
        public string MaterialName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
