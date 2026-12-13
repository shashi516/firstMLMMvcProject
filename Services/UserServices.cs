using Dapper;
using FirstMLMMVC.Interfaces;
using FirstMLMMVC.ViewModel;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.RegularExpressions;

namespace FirstMLMMVC.Services
{
    public class UserServices:IUserServices
    {
        private readonly string _connectionString;
        public UserServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<DashboardPageVM?> GetDashboardAsync(long regNo)
        {
            using var connection = new SqlConnection(_connectionString);
            var model = new DashboardPageVM();

            var parameters = new DynamicParameters();
            parameters.Add("@regno", regNo);

            model.Dashboard= await connection.QueryFirstOrDefaultAsync<DashboardVM>(
                "SPGetDashboard",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            //model.Team= await connection.QueryFirstOrDefaultAsync<TeamSummery>(
            //    "Sp_GetTeamStatus",parameters, commandType: CommandType.StoredProcedure
            //);
            model.Capping = await connection.QueryFirstOrDefaultAsync<CappingUsedVM>(
                "sp_GetAllCappingUsed", parameters, commandType: CommandType.StoredProcedure
                );
            return model;
        }
        public async Task<ProfileVM?> GetProfileAsync(long regNo)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@regno", regNo);
            var profile = await connection.QueryFirstOrDefaultAsync<ProfileVM>(
                "SpGetEditProfileDetail",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            return profile;
        }
        public async Task<bool> UpdateProfileImageAsync(long id, string? profileImage)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                var parameters = new DynamicParameters();
                parameters.Add("@regno", id);
                parameters.Add("@profilepic", profileImage);
                var rows = await connection.ExecuteAsync(
                    "update member_master set profilepic=@profilepic where regno=@regno",
                    parameters
                );
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
