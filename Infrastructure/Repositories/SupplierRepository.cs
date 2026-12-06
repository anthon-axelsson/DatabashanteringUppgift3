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
    public class SupplierRepository : GenericRepository<Supplier>, ISupplierRepository
{
    public SupplierRepository(PostgresConnectionFactory connectionFactory)
        : base(connectionFactory, "suppliers", "supplier_id")
    {
    }

    public override async Task AddAsync(Supplier entity)
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            INSERT INTO suppliers (name, address, contactperson, phone, email)
            VALUES (@Name, @Address, @ContactPerson, @Phone, @Email)
            RETURNING supplier_id;
            """;
        entity.SupplierId = await connection.ExecuteScalarAsync<int>(sql, entity);
    }

    public override async Task UpdateAsync(Supplier entity)
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            UPDATE suppliers
            SET name = @Name,
                address = @Address,
                contactperson = @ContactPerson,
                phone = @Phone,
                email = @Email
            WHERE supplier_id = @SupplierId;
            """;
        await connection.ExecuteAsync(sql, entity);
    }

    public async Task<IEnumerable<Supplier>> GetAllWithIngredientsAsync()
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            SELECT s.supplier_id AS SupplierId,
                   s.name AS Name,
                   s.address AS Address,
                   s.contactperson AS ContactPerson,
                   s.phone AS Phone,
                   s.email AS Email,
                   i.ingredient_id AS IngredientId,
                   i.name AS Name,
                   i.price_per_kg AS PricePerKg,
                   i.storage_units AS StorageUnits,
                   i.supplier_id AS SupplierId
            FROM suppliers s
            LEFT JOIN ingredients i ON s.supplier_id = i.supplier_id
            ORDER BY s.supplier_id, i.ingredient_id;
            """;

        var lookup = new Dictionary<int, Supplier>();

        await connection.QueryAsync<Supplier, Ingredient, Supplier>(
            sql,
            (supplier, ingredient) =>
            {
                if (!lookup.TryGetValue(supplier.SupplierId, out var existing))
                {
                    existing = supplier;
                    lookup[existing.SupplierId] = existing;
                }

                if (ingredient is not null && ingredient.IngredientId > 0)
                {
                    existing.Ingredients.Add(ingredient);
                }

                return existing;
            },
            splitOn: "IngredientId");

        return lookup.Values;
    }
}
}