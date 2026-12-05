using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Ingredient
    {
        public int IngredientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public double PricePerKg { get; set; }
        public double StorageUnits { get; set; }
        public int SupplierId { get; set; }

        public Supplier? Supplier { get; set; }
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
        public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    }
}