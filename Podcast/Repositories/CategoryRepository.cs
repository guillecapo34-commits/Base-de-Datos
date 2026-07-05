using Dapper;
using Microsoft.Data.SqlClient;
using Podcast.Models;

namespace Podcast.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly string _connectionString;

        public CategoryRepository(IConfiguration configuration)
        {
            this._connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            using SqlConnection conn = new SqlConnection(this._connectionString);
            return await conn.QueryAsync<Category>(
                @"SELECT id_categoria AS IdCategory,
                  nombre AS Name,
                  descripcion AS Description
                  FROM CATEGORIA"
            );
        }
        public async Task<int> InsertAsync(Category category)
        {
            using SqlConnection conn = new SqlConnection(this._connectionString);
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO CATEGORIA (nombre, descripcion)
                  VALUES (@nombre, @descripcion);
                  SELECT SCOPE_IDENTITY();",
                new { nombre = category.Name, descripcion = category.Description }
            );
        }
    }
}
