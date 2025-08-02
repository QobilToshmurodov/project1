using Oracle.ManagedDataAccess.Client;
using Project1.Models;
using Dapper;

namespace Project1
{
    public class ProductsRepository
    {
        private readonly string _connectionString;

        public ProductsRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<ProductsModel>> GetAllproducts()
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = "SELECT Id, Name, Price, Createdat FROM Products";
            var result = await connection.QueryAsync<ProductsModel>(sql);
            return result;
        }
        public async Task<ProductsModel> CreateProduct(ProductsModel product)
        {
            using var connection = new OracleConnection(_connectionString);

            string sql = @"INSERT INTO Products (Name, Price, Createdat)
                   VALUES (:Name, :Price, :Createdat)";

            await connection.ExecuteAsync(sql, product );
            return product;
        }
        public async Task<ProductsModel> UpdateProduct(int id, ProductsModel product)
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = @"UPDATE Products SET Name = :Name,
                            Price = :Price,
                            Createdat = :Createdat
                        WHERE id = :id";

            await connection.ExecuteAsync(sql, new {id=id,product.Name,product.Price,product.CreateDat});
            return product;
        }
        public async Task DeleteProduct(int id)
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = @"DELETE FROM products WHERE id=:id";
            await connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<ProductsModel?> GetById(int id)
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = "SELECT Id, Name, Price, Createdat FROM Products WHERE Id = :Id";

            return await connection.QueryFirstOrDefaultAsync<ProductsModel>(sql, new { Id = id });
        }
    }
}
