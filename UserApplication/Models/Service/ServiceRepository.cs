using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.Common;


namespace UserApplication.Models.Service
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly IConfiguration _configuration;
        private IDbConnection _connection;

        public ServiceRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connection = new SqlConnection(_configuration.GetConnectionString("SqlConnection"));
        }
        public async Task<IEnumerable<ServiceModel>> GetAllAsync()
        {
            var sql = $"Select * from Services";
            using var con= _connection;
            return await con.QueryAsync<ServiceModel>(sql);
        }
        
        public async Task<ServiceModel> GetByIdAsync(int Serviceid)
        {

            var sql =$"Select * from Services where Serviceid={Serviceid}";
            using var con = _connection;
            return await con.QueryFirstAsync<ServiceModel>(sql, new {serviceid=Serviceid});

        }
        
        public async Task<bool> AddServiceAsync(ServiceModel service)
        {
            var sql = $"Insert into Services values('{service.Servicename}')";
            using var con = _connection;
            return await con.ExecuteAsync(sql,service)>0;

        }

        public async Task<bool> UpdateServiceAsync(int serviceid, ServiceModel service)
        {
            if (service.Serviceid == serviceid)
            {
                var sql = $"update Services set Servicename='{service.Servicename}' where Serviceid={serviceid}";
                using var con = _connection;
                return await con.ExecuteAsync(sql, new { Serviceid = serviceid, service.Servicename }) > 0;
            }
            return false;
        }
        //public async Task<bool> DeleteServiceAsync(int serviceid)
        //{
        //    var sql = $"delete from Services where Serviceid={serviceid}";
        //    using var con = _connection;
        //    return await con.ExecuteAsync(sql, new { serviceid = serviceid })>0;
        //}

        public async Task<bool> DeleteServiceAsync(int serviceid)
        {
            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            using var tran = _connection.BeginTransaction();
            try
            {
              
                await _connection.ExecuteAsync(
                    "DELETE FROM Usercase WHERE Serviceid = @serviceid",
                    new { serviceid }, tran
                );

               
                var rows = await _connection.ExecuteAsync(
                    "DELETE FROM Services WHERE Serviceid = @serviceid",
                    new { serviceid }, tran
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