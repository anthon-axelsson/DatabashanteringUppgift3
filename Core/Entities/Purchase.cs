using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Purchase
    {
        public int PurchaseId { get; set; }
        public int IngredientId { get; set; }
        public double QuantityKg { get; set; }
        public DateTime PurchaseDate { get; set; }

        public Ingredient? Ingredient { get; set; }
    }
}