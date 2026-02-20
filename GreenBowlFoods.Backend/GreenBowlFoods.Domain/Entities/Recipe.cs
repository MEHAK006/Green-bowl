using System;
using System.Collections.Generic;

namespace GreenBowlFoods.Domain.Entities
{
    public class Recipe
    {
        public int RecipeID { get; set; }
        public int ProductID { get; set; }
        public string RecipeName { get; set; } = string.Empty;
        public decimal? TotalYieldKg { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual Product Product { get; set; } = null!;
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
        public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
        public virtual ICollection<ProductionBatch> ProductionBatches { get; set; } = new List<ProductionBatch>();
    }
}
