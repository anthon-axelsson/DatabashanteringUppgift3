using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Core.Interfaces;
using Dapper;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public abstract class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly PostgresConnectionFactory ConnectionFactory;
        private readonly string _tableName;
        private readonly string _idColumnName;

        protected GenericRepository(
            PostgresConnectionFactory connectionFactory,
            string tableName,
            string idColumnName)
        {
            ConnectionFactory = connectionFactory;
            _tableName = tableName;
            _idColumnName = idColumnName;
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            using var connection = ConnectionFactory.CreateConnection();
            var sql = $"SELECT * FROM {_tableName} WHERE {_idColumnName} = @Id;";
            return await connection.QuerySingleOrDefaultAsync<T>(sql, new { Id = id });
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            using var connection = ConnectionFactory.CreateConnection();
            var sql = $"SELECT * FROM {_tableName};";
            return await connection.QueryAsync<T>(sql);
        }

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            var allItems = await GetAllAsync();
            return allItems.AsQueryable().Where(predicate).ToList();
        }

        public abstract Task AddAsync(T entity);
        public abstract Task UpdateAsync(T entity);

        public virtual async Task DeleteAsync(T entity)
        {
            var idProperty = typeof(T).GetProperties()
                .FirstOrDefault(p => string.Equals(p.Name, _idColumnName.Replace("_", ""), StringComparison.OrdinalIgnoreCase));

            if (idProperty is null)
                throw new InvalidOperationException($"Kunde inte hitta primärnyckelsegenskap för {_tableName}.");

            var idValue = idProperty.GetValue(entity);

            using var connection = ConnectionFactory.CreateConnection();
            var sql = $"DELETE FROM {_tableName} WHERE {_idColumnName} = @Id;";
            await connection.ExecuteAsync(sql, new { Id = idValue });
        }
    }
}