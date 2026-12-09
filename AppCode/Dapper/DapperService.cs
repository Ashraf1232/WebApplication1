using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using WebApplication1.AppCode.InterFace;

namespace WebApplication1.AppCode.Dapper
{
	public class DapperService : IDapperService
	{
		private readonly IConfiguration _configuration;
		public DapperService(IConfiguration configuration)
		{
			_configuration = configuration;
		}

		public async Task<T> GetAsync<T>(string sp, object param = null, CommandType commandType = CommandType.Text)
		{
			T result;
			using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("defaultConnection")))
			{
				var response = await db.QueryAsync<T>(sp, param, commandType: commandType);
				result = response.FirstOrDefault();
			}
			return result;
		}
		public async Task<IEnumerable<T>> AllGetAsync<T>(string sp, object param = null, CommandType commandType = CommandType.StoredProcedure)
		{
			using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("defaultConnection")))
			{
				var result = await db.QueryAsync<T>(sp, param, commandType: commandType);
			    return result.ToList();
			}
		}

	}
}


// Package Install
// using Dapper;
// using Microsoft.Data.SqlClient;
