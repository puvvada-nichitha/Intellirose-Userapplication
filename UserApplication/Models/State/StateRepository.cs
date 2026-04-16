using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;

namespace UserApplication.Models.State
{
    public class StateRepository: IStateRepository
    {

        private readonly IConfiguration _configuration;
        private IDbConnection _connection;
        public StateRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connection = new SqlConnection(_configuration.GetConnectionString("SqlConnection"));
        }

        public async Task<IEnumerable<StateModel>> GetAllAsync()
        {
            var sql = "select * from States";
            using var con = _connection;
            return await con.QueryAsync<StateModel>(sql);
        }
    }
}
