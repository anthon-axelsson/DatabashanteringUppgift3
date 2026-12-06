using Dapper;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class PurchaseRepository : GenericRepository<Purchase>, IPurchaseRepository
{
    public PurchaseRepository(PostgresConnectionFactory connectionFactory)
        : base(connectionFactory, "purchases", "purchase_id")
    {
    }

    public override async Task AddAsync(Purchase entity)
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            INSERT INTO purchases (ingredient_id, quantity_kg, purchase_date)
            VALUES (@IngredientId, @QuantityKg, @PurchaseDate)
            RETURNING purchase_id;
            """;
        entity.PurchaseId = await connection.ExecuteScalarAsync<int>(sql, entity);
    }

    public override async Task UpdateAsync(Purchase entity)
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            UPDATE purchases
            SET ingredient_id = @IngredientId,
                quantity_kg = @QuantityKg,
                purchase_date = @PurchaseDate
            WHERE purchase_id = @PurchaseId;
            """;
        await connection.ExecuteAsync(sql, entity);
    }

    public async Task<IEnumerable<Purchase>> GetAllWithIngredientAsync()
    {
        using var connection = ConnectionFactory.CreateConnection();
        const string sql = """
            SELECT pu.purchase_id AS PurchaseId,
                   pu.ingredient_id AS IngredientId,
                   pu.quantity_kg AS QuantityKg,
                   pu.purchase_date AS PurchaseDate,
                   i.ingredient_id AS IngredientId,
                   i.name AS Name,
                   i.price_per_kg AS PricePerKg,
                   i.storage_units AS StorageUnits,
                   i.supplier_id AS SupplierId
            FROM purchases pu
            JOIN ingredients i ON pu.ingredient_id = i.ingredient_id
            ORDER BY pu.purchase_date DESC, pu.purchase_id DESC;
            """;

        return await connection.QueryAsync<Purchase, Ingredient, Purchase>(
            sql,
            (purchase, ingredient) =>
            {
                purchase.Ingredient = ingredient;
                return purchase;
            },
            splitOn: "IngredientId");
    }
}