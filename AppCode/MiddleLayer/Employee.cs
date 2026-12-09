using System.Collections.Generic;
using System.Data;
using WebApplication1.AppCode.Dapper;
using WebApplication1.AppCode.InterFace;
using WebApplication1.Models;

namespace WebApplication1.AppCode.MiddleLayer
{
	public class Employee : IEmployee
	{
		private readonly IDapperService _dapper;

		public Employee(IDapperService dapper)
		{
			_dapper = dapper;
		}

		public async Task<IEnumerable<Employees>> GetEmployee(int Id)
		{
			const string InlineQuery = "Select * from tbl_Employees where (Id = @id OR @id = 0)";
			var result = await _dapper.AllGetAsync<Employees>(InlineQuery,
				new
				{
					id = Id
				},
				CommandType.Text

			);
			return result ?? Enumerable.Empty<Employees>();

		}

		public async Task<Response> AddOrUpdateEmployee(Employees employees)
		{
			var response =  new Response();
			const string StoreProcedure = "Proc_AddOrUpdateEmployee";
			response = await _dapper.GetAsync<Response>(StoreProcedure,
				new
				{
					employees.Id,
					employees.Name,
					employees.Email,
					employees.Mobile,
					employees.Salary,
					employees.DesignationId
				},
				CommandType.StoredProcedure

			);
			return response;

		}

		public async Task<Response> DeleteEmployee(int Id)
		{
			var response = new Response();
			const string InlineQuery = "DELETE FROM tbl_Employees WHERE Id = @Id; SELECT 1 AS StatusCode, 'EMPLOYEE DELECTED SUCCESSFULLY' AS ResponseText";
			response = await _dapper.GetAsync<Response>(InlineQuery,
				new
				{
					Id
				},
				CommandType.Text
			);
			return response;

		}


	}
}
