using Oracle.ManagedDataAccess.Client;
using System.Data;
using Dapper;
using Project1.Models;
using Npgsql;

namespace Project1
{
    public interface IUserRepository
    {
        Task<UsersModel> CreateUser(UsersModel user);
        Task<UsersModel?> GetByUsername(string username);
    }
    public class UserRepository : IUserRepository

    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<UsersModel>> GetAllUsers()
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = "SELECT Id, UserName, PasswordHash, RoleId FROM Users";
            var result = await connection.QueryAsync<UsersModel>(sql);
            return result;
        }
        public async Task<UsersModel> CreateUser(UsersModel user)
        {
            using var connection = new OracleConnection(_connectionString);

            string sql = @"INSERT INTO Users (UserName, PasswordHash, RoleId)
                   VALUES (:UserName, :PasswordHash, :RoleId)";

            await connection.ExecuteAsync(sql, user);
            return   user;
        }
        public async Task<UsersModel> UpdateUser(int id, UsersModel user)
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = @"UPDATE Users SET UserName = :UserName,PasswordHash = :PasswordHash, RoleId = :RoleId WHERE Id = :Id";

            await connection.ExecuteAsync(sql, new {
                Id = id,
        user.UserName,
        user.PasswordHash,
        user.RoleId
    });
            return user;
        }
        public async Task DeleteUser(int id)
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = @"DELETE FROM users WHERE id=:id";
            await connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<UsersModel?> GetById(int id)
        {
            using var connection = new OracleConnection(_connectionString);
            var sql = "SELECT Id, UserName, PasswordHash, RoleId FROM Users WHERE Id = :Id";

            return await connection.QueryFirstOrDefaultAsync<UsersModel>(sql, new { Id = id });
        }

        public async Task<UsersModel?> GetByUsername(string username)
        {
            using var connection = new OracleConnection(_connectionString);
            string sql = @"SELECT ID, USERNAME, PASSWORDHASH, ROLEID 
                           FROM USERS 
                           WHERE USERNAME = :Username";

            return await connection.QueryFirstOrDefaultAsync<UsersModel>(sql, new { Username = username });
        }
        //public async Task<IEnumerable<UserWithRoles>> GetAllUsersWithRoles()
        //{
        //    string connectionString = _connectionString.GetConne
        //    using var connection = new NpgsqlConnection(connectionString);
        //    return await connection.QueryAsync<UserWithRoles>("SELECT * FROM GetAllUsersWithRoles()");
        //}

    }
}

