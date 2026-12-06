using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;
using Dapper;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class IngredientRepository : GenericRepository<Ingredient>, IIngredientRepository
{
    public IngredientRepository(PostgresConnectionFactory connectionFactory)
        : base(connectionFactory, "ingredients", "ingredient_id")
    {
    }

    public override async Task AddAsync(Ingredient entity)
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            INSERT INTO ingredients (name, price_per_kg, storage_units, supplier_id)
            VALUES (@Name, @PricePerKg, @StorageUnits, @SupplierId)
            RETURNING ingredient_id;
            """;
        entity.IngredientId = await connection.ExecuteScalarAsync<int>(sql, entity);
    }

    public override async Task UpdateAsync(Ingredient entity)
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            UPDATE ingredients
            SET name = @Name,
                price_per_kg = @PricePerKg,
                storage_units = @StorageUnits,
                supplier_id = @SupplierId
            WHERE ingredient_id = @IngredientId;
            """;
        await connection.ExecuteAsync(sql, entity);
    }

    public async Task<IEnumerable<Ingredient>> GetAllWithSupplierAsync()
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            SELECT i.ingredient_id AS IngredientId,
                   i.name AS Name,
                   i.price_per_kg AS PricePerKg,
                   i.storage_units AS StorageUnits,
                   i.supplier_id AS SupplierId,
                   s.supplier_id AS SupplierId,
                   s.name AS Name,
                   s.address AS Address,
                   s.contactperson AS ContactPerson,
                   s.phone AS Phone,
                   s.email AS Email
            FROM ingredients i
            JOIN suppliers s ON i.supplier_id = s.supplier_id
            ORDER BY i.name;
            """;

        return await connection.QueryAsync<Ingredient, Supplier, Ingredient>(
            sql,
            (ingredient, supplier) =>
            {
                ingredient.Supplier = supplier;
                return ingredient;
            },
            splitOn: "SupplierId");
    }

    public async Task<IEnumerable<Ingredient>> GetLowStockAsync(double thresholdKg)
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            SELECT i.ingredient_id AS IngredientId,
                   i.name AS Name,
                   i.price_per_kg AS PricePerKg,
                   i.storage_units AS StorageUnits,
                   i.supplier_id AS SupplierId,
                   s.supplier_id AS SupplierId,
                   s.name AS Name,
                   s.address AS Address,
                   s.contactperson AS ContactPerson,
                   s.phone AS Phone,
                   s.email AS Email
            FROM ingredients i
            JOIN suppliers s ON i.supplier_id = s.supplier_id
            WHERE i.storage_units < @ThresholdKg
            ORDER BY i.storage_units ASC;
            """;

        return await connection.QueryAsync<Ingredient, Supplier, Ingredient>(
            sql,
            (ingredient, supplier) =>
            {
                ingredient.Supplier = supplier;
                return ingredient;
            },
            new { ThresholdKg = thresholdKg },
            splitOn: "SupplierId");
    }
}
}