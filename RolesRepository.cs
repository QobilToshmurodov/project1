using Oracle.ManagedDataAccess.Client;
using Project1.Models;
using Dapper;

namespace Project1
{
    public class RolesRepository
    {
        private readonly string _connectionString;
        public RolesRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }
        public async Task<IEnumerable<RolesModel>> GetAllRoles()
        {
             using  var connection = new OracleConnection(_connectionString);
             var sql = "SELECT id, name FROM ROLES";
             var result = await connection.QueryAsync<RolesModel>(sql);
             return result;


        }
        public async Task<RolesModel> CreareRoles(RolesModel role)
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = "INSERT INTO Roles (Name)" +
                "VALUES (:Name)";
            await connection.ExecuteAsync(sql, role);
            return role;
        }
        public async Task<RolesModel> UpdateRoles(int id,RolesModel role)
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = "UPDATE Roles SET Name=:Name WHERE id=:id";
            await connection.ExecuteAsync(sql, role);
            return role;
        }
        public async Task DeleteRoles(int id)
        {
            using var connection =new OracleConnection(_connectionString);
            var sql = "DELETE FROM Roles WHERE id=:id";
            await connection.ExecuteAsync(sql, new { id = id});

        }
        public async Task<RolesModel> GetById(int id)
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = "SELECT id,name FROM Roles Where id=:id";
            return await connection.QueryFirstOrDefaultAsync<RolesModel>(sql, new {id=id});
        }
    }
}
