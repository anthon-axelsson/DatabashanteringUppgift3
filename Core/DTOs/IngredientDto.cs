using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public record IngredientDto(
    int IngredientId,
    string Name,
    double PricePerKg,
    double StorageUnits,
    int SupplierId,
    string SupplierName
);
}