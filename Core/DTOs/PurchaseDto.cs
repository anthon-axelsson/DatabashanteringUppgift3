using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public record PurchaseDto(
    int PurchaseId,
    int IngredientId,
    string IngredientName,
    double QuantityKg,
    DateTime PurchaseDate
);
}