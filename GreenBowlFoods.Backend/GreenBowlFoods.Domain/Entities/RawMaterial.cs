using System;
using System.Collections.Generic;

namespace GreenBowlFoods.Domain.Entities
{
    public class RawMaterial
    {
        public int MaterialID { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Grain, Legume, Vegetable, Spice, Oil, Packaging, Other
        public bool AllergenFlag { get; set; } = false;
        public string UnitOfMeasure { get; set; } = string.Empty; // kg, g, L, mL, pcs, bag
        public string StorageCondition { get; set; } = string.Empty; // Ambient, Refrigerated, Frozen
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public bool Status { get; set; } = true;

        // Navigation properties
        public virtual User? Creator { get; set; }
        public virtual User? Updater { get; set; }
        public virtual ICollection<RawMaterialInventory> Inventories { get; set; } = new List<RawMaterialInventory>();
        public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
    }
}
