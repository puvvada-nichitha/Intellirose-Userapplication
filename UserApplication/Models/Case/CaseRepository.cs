using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace UserApplication.Models.Case
{
    public class CaseRepository:ICaseRepository
    {
        private readonly IConfiguration _configuration;
        private IDbConnection _connection;
        public CaseRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connection = new SqlConnection(_configuration.GetConnectionString("SqlConnection"));
        }
        public async Task<int> GetLastCaseIdAsync()
        {
            var sql = "SELECT ISNULL(MAX(Caseid), 0) FROM Usercase";
            using var con = _connection;
            return await con.ExecuteScalarAsync<int>(sql);
        }

        public async Task<IEnumerable<CaseModel>> Getall()
        {
            var sql = $"Select * from Usercase";
            using var conn = _connection;
            return await conn.QueryAsync<CaseModel>(sql);

        }
       

        public async Task<IEnumerable<CaseModel>> GetAllById(int caseid)
        {
            var sql = @"SELECT *  FROM Usercase WHERE Caseid = @Caseid"; ;

            using var conn = _connection;
            return await conn.QueryAsync<CaseModel>(sql, new { caseid });

        }
        public async Task<bool> AddCaseDetails(CaseModel user)
        {
            var sql = @"INSERT INTO Usercase 
            (Caseid,Firstname, Middlename, Lastname, Dob, Phoneno, Email, Street1, Street2, City, Stateid, Zipcode, Sourceid, Serviceid, Recordcreationdate)
            VALUES (@Caseid,@Firstname, @Middlename, @Lastname, @Dob, @Phoneno, @Email, @Street1, @Street2, @City, @Stateid, @Zipcode, @Sourceid, @Serviceid,@Recordcreationdate)";
            using var conn = _connection;
            return await conn.ExecuteAsync(sql, user) > 0;

        }

        public async Task<bool> UpdateCaseDetails(int caseid, CaseModel user)
        {
            var sql = $"update Usercase set  Fi-rstname='{user.Firstname}' , Middlename='{user.Middlename}', Lastname='{user.Lastname}', Dob='{user.Dob}', Phoneno={user.Phoneno}, Email='{user.Email}',Street1='{user.Street1}', Street2='{user.Street2}', City='{user.City}', Stateid={user.Stateid}, Zipcode={user.Zipcode},Sourceid={user.Sourceid}, Serviceid={user.Serviceid}, Recordcreationdate={user.Recordcreationdate} where Caseid={caseid} ";
            using var conn = _connection;
            return await conn.ExecuteAsync(sql) > 0;

        }
        public async Task<bool> DeleteCaseDetails(int caseid)
        {
            var sql = $"delete from Usercase where caseid={caseid} ";
            using var conn = _connection;
            return await conn.ExecuteAsync(sql) > 0;

        }
    }
}
