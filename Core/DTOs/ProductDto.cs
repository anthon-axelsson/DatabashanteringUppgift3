using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.DTOs
{
    public record ProductDto(
    int ProductId,
    string Name,
    string? Description,
    IReadOnlyList<RecipeItemDto> RecipeItems
);
}