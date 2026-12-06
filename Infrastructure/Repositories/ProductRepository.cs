using Dapper;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(PostgresConnectionFactory connectionFactory)
            : base(connectionFactory, "products", "product_id")
        {
        }

        public override async Task AddAsync(Product entity)
        {
            using var connection = ConnectionFactory.CreateConnection();
            const string sql = """
            INSERT INTO products (name, description)
            VALUES (@Name, @Description)
            RETURNING product_id;
            """;
            entity.ProductId = await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public override async Task UpdateAsync(Product entity)
        {
            using var connection = ConnectionFactory.CreateConnection();
            const string sql = """
            UPDATE products
            SET name = @Name,
                description = @Description
            WHERE product_id = @ProductId;
            """;
            await connection.ExecuteAsync(sql, entity);
        }

        public async Task<IEnumerable<Product>> GetAllWithRecipesAndSuppliersAsync()
        {
            using var connection = ConnectionFactory.CreateConnection();
            const string sql = """
            SELECT p.product_id AS ProductId,
                   p.name AS Name,
                   p.description AS Description,
                   r.product_id AS ProductId,
                   r.ingredient_id AS IngredientId,
                   r.amount_kg AS AmountKg,
                   i.ingredient_id AS IngredientId,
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
            FROM products p
            LEFT JOIN recipes r ON p.product_id = r.product_id
            LEFT JOIN ingredients i ON r.ingredient_id = i.ingredient_id
            LEFT JOIN suppliers s ON i.supplier_id = s.supplier_id
            ORDER BY p.product_id, i.name;
            """;

            var lookup = new Dictionary<int, Product>();

            await connection.QueryAsync<Product, Recipe, Ingredient, Supplier, Product>(
                sql,
                (product, recipe, ingredient, supplier) =>
                {
                    if (!lookup.TryGetValue(product.ProductId, out var existing))
                    {
                        existing = product;
                        lookup[existing.ProductId] = existing;
                    }

                    if (recipe is not null && recipe.IngredientId > 0)
                    {
                        if (ingredient is not null && ingredient.IngredientId > 0)
                        {
                            ingredient.Supplier = supplier;
                            recipe.Ingredient = ingredient;
                        }

                        existing.Recipes.Add(recipe);
                    }

                    return existing;
                },
                splitOn: "ProductId,IngredientId,SupplierId");

            return lookup.Values;
        }
    }
}