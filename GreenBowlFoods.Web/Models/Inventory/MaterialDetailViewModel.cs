namespace GreenBowlFoods.Web.Models.Inventory
{
    public class MaterialDetailViewModel : MaterialViewModel
    {
        public string SupplierName { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; }
        public string Location { get; set; } = string.Empty;
    }
}
