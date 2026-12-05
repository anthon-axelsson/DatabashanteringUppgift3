using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Entities
{

    public class Recipe
    {
        public int ProductId { get; set; }
        public int IngredientId { get; set; }
        public double AmountKg { get; set; }

        public Product? Product { get; set; }
        public Ingredient? Ingredient { get; set; }
    }
}