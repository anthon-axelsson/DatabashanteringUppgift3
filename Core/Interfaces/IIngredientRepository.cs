using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IIngredientRepository : IGenericRepository<Ingredient>
    {
        Task<IEnumerable<Ingredient>> GetAllWithSupplierAsync();
        Task<IEnumerable<Ingredient>> GetLowStockAsync(double thresholdKg);
    }
}