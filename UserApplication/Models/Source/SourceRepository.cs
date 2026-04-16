using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace UserApplication.Models.Source
{
    public class SourceRepository:ISourceRepository
    {
        private readonly IConfiguration _configuration;
        private  IDbConnection _connection;
        public SourceRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connection = new SqlConnection(_configuration.GetConnectionString("SqlConnection"));
        }

        public async Task<IEnumerable<SourceModel>> GetAllAsync()
        {
            var sql = "select * from sources";
            using var con = _connection;
            return await con.QueryAsync<SourceModel>(sql);
        }
        public async Task<SourceModel> GetByIdAsync(int sourceid)
        {
            var sql = "select * from Sources where sourceid=" + sourceid;
            using var con= _connection;
            return await con.QueryFirstOrDefaultAsync<SourceModel>(sql, new { sourceid = sourceid });

        }
        public async Task<bool> AddSourceAsync(SourceModel source)
        {
            var sql = $"insert into Sources values ('{source.Sourcename}')";
            using var con = _connection;
            return await con.ExecuteAsync(sql,source)>0;

        }
        public async Task<bool> UpdateSourceAsync(int sourceid,SourceModel source)
        {
            var sql = "UPDATE Sources SET Sourcename = @Sourcename WHERE Sourceid = @Sourceid";
            using var con = _connection;
            return await con.ExecuteAsync(sql, new { Sourceid = sourceid, source.Sourcename }) > 0;

        }
        //public async Task<bool> DeleteSourceAsync(int sourceid)
        //{

        //    var sql = "DELETE FROM Sources WHERE Sourceid = @sourceid";
        //    using var con = _connection;
        //    return await con.ExecuteAsync(sql, new {sourceid=sourceid})>0;
        //}
        public async Task<bool> DeleteSourceAsync(int sourceid)
        {
            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            using var tran = _connection.BeginTransaction();
            try
            {
              
                await _connection.ExecuteAsync(
                    "DELETE FROM Usercase WHERE Sourceid = @sourceid",
                    new { sourceid }, tran
                );

                
                var rows = await _connection.ExecuteAsync(
                    "DELETE FROM Sources WHERE Sourceid = @sourceid",
                    new { sourceid }, tran
                );

                tran.Commit();
                return rows > 0;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

    }
}
