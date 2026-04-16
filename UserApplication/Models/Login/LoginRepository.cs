using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace UserApplication.Models.Login
{
    public class LoginRepository : ILoginRepository
    {
        private readonly string _connectionString;

        public LoginRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("SqlConnection");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<IEnumerable<LoginModel>> Getall()
        {
            var sql = "SELECT * FROM Userdetails";
            using var conn = CreateConnection(); 
            return await conn.QueryAsync<LoginModel>(sql);
        }

        public async Task<IEnumerable<LoginModel>> GetAllByEmail(string email)
        {
            var sql = "SELECT * FROM Userdetails WHERE Email = @Email";
            using var conn = CreateConnection();
            return await conn.QueryAsync<LoginModel>(sql, new { Email = email });
        }

        public async Task<bool> AddLoginDetails(LoginModel login)
        {
            var sql = "INSERT INTO Userdetails (Email, Password, Name, Active) VALUES (@Email, @Password, @Name, @Active)";
            using var conn = CreateConnection();
            return await conn.ExecuteAsync(sql, login) > 0;
        }

        public async Task<bool> UpdateLoginDetails(int active, string email)
        {
            var sql = "UPDATE Userdetails SET Active = @Active WHERE Email = @Email";
            using var conn = CreateConnection();
            return await conn.ExecuteAsync(sql, new { Active = active, Email = email }) > 0;
        }

        public async Task<bool> DeleteLoginDetails(string email)
        {
            var sql = "DELETE FROM Userdetails WHERE Email = @Email";
            using var conn = CreateConnection();
            return await conn.ExecuteAsync(sql, new { Email = email }) > 0;
        }
    }
}
