using System.Collections;
using System.Data;
using WebApplication1.AppCode.InterFace;
using WebApplication1.Models;

namespace WebApplication1.AppCode.MiddleLayer
{
	public class Employee1 : IEmployee1
	{

		private readonly IDapperService _dapper;

		public Employee1(IDapperService dapper)
		{
			_dapper = dapper;
		}


		public async Task<IEnumerable<Employees>> GetEmployees(int Id)
		{
			const string inlineQuery = "Select * from tbl_Employees where Id = @Id OR @Id = 0";
			var result = await _dapper.AllGetAsync<Employees>(inlineQuery, new { Id }, CommandType.Text);
			return result ?? Enumerable.Empty<Employees>();

		}

		public async Task<Response> AddOrUpdateEmployees(Employees employees)
		{
			var res = new Response();
			const string storeProcedure = "Proc_AddOrUpdateEmployees";
			res = await _dapper.GetAsync<Response>(storeProcedure,
				new
				{
					employees.Id,
				},
				CommandType.Text);
			return res;

		}

		public async Task<Response> DeleteEmployees(int Id)
		{
			var res = new Response();
			const string inlineQuery = "Delete from tbl_Employees where Id = @Id Select 1 As StatusCode , 'Deleted Employees' As ResponseText";
			res = await _dapper.GetAsync<Response>(inlineQuery,
				new
				{
					Id,
				},
				CommandType.Text);
			return res;

		}



	}
}
