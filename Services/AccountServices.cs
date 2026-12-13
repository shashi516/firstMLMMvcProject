using Dapper;
using FirstMLMMVC.Interfaces;
using FirstMLMMVC.ViewModel;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FirstMLMMVC.Services
{
    public class AccountServices:IAccount
    {
        private readonly string _connectionString;
       
        public AccountServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<long>RegisterAsync(RegisterVM rvm)
        {
            try
            {
                using var con = new SqlConnection(_connectionString);
                var parameters = new DynamicParameters();
                parameters.Add("@introRegNo", rvm.IntroRegNo);
                parameters.Add("@introSide", rvm.IntroSide);
                parameters.Add("@fName", rvm.FName);
                parameters.Add("@lName", rvm.LName);
                parameters.Add("@mobile", rvm.Mobile);
                parameters.Add("@email", rvm.Email);
                parameters.Add("@LoginId", rvm.LoginId);
                parameters.Add("@pass", rvm.Pass);
                parameters.Add("@address", rvm.Address);
                parameters.Add("@private_key", rvm.PrivateKey);
                parameters.Add("@cid", rvm.Cid);
                parameters.Add(
                    "@intResult",
                    dbType: DbType.Int32,
                    direction: ParameterDirection.Output
                );
                await con.ExecuteAsync("sp_insertnetworkb", parameters, commandType: CommandType.StoredProcedure);
                return parameters.Get<int>("@intResult");
            }
            catch(Exception ex)
            {
                return -4;
            }
        }
        public async Task<long?> GetinroRegnoasync(string loginid)
        {
            using var con =new SqlConnection(_connectionString);
            var qry = @" SELECT 
                         regno,name FROM member_master 
                         WHERE loginid = @loginid";

            return await con.QueryFirstOrDefaultAsync<long?>(
                qry,
                new { loginid }
            );
        }
        public async Task<SponsorDetailsVM?> getsponsorDetailsAsync(string loginid)
        {
            using var con = new SqlConnection(_connectionString);
            var qry = @" SELECT 
                         regno,name FROM member_master 
                         WHERE loginid = @loginid";

            return await con.QueryFirstOrDefaultAsync<SponsorDetailsVM?>(
                qry,
                new { loginid }
            );
        }
        public async Task<ConfirmationVM?> getloginDetailsasync(string regno)
        {
            using var con = new SqlConnection(_connectionString);
            var qry = @" SELECT 
                         ml.regno,mm.name,ml.loginid,ml.password FROM member_master mm left join member_login ml
                         on mm.regno=ml.regno WHERE mm.regno = @regno";

            return await con.QueryFirstOrDefaultAsync<ConfirmationVM?>(
                qry,
                new { regno }
            );
        }
        public async Task<LoginResponseVM?> LoginAsync(
        string loginId,
        string password,
        string ipAddress)
        {
            using var con = new SqlConnection(_connectionString);

            var parameters = new DynamicParameters();

            parameters.Add("@loginid", loginId);
            parameters.Add("@Password", password);
            parameters.Add("@IPAddress", ipAddress);

            return await con.QueryFirstOrDefaultAsync<LoginResponseVM>(
                "sp_memberlogin",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
