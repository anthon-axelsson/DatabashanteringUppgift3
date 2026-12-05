using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public record RecipeItemDto(
    int IngredientId,
    string IngredientName,
    double AmountKg,
    string SupplierName
);
}