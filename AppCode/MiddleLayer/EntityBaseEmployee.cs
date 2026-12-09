using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using WebApplication1.AppCode.Dapper;
using WebApplication1.AppCode.InterFace;
using WebApplication1.Models;

namespace WebApplication1.AppCode.MiddleLayer
{
	public class EntityBaseEmployee : IEntityBaseEmployee
	{
		private readonly EntityDbContext _entity;

		public EntityBaseEmployee(EntityDbContext connection)
		{
			_entity = connection;
		}

		public async Task<IEnumerable<Employees>> GetEmployee(int Id)
		{
			var result = await _entity.tbl_Employees
				.Where(x => Id == 0 || x.Id == Id)
				.ToListAsync();

			return result;
		}

		public async Task<Response> AddOrUpdateEmployee(Employees employees)
		{
			var response = new Response();

			if (employees.Id == 0)
			{
				await _entity.tbl_Employees.AddAsync(employees);
				response.StatusCode = ResponseStatus.Success;
				response.ResponseText = "EMPLOYEE ADDED SUCCESSFULLY";
			}
			else
			{
				var data = await _entity.tbl_Employees.FirstOrDefaultAsync(x => x.Id == employees.Id);

				if (data == null)
				{
					response.StatusCode = ResponseStatus.Failed;
					response.ResponseText = "EMPLOYEE NOT FOUND";
					return response;
				}

				data.Name = employees.Name;
				data.Email = employees.Email;
				data.Mobile = employees.Mobile;
				data.Salary = employees.Salary;
				data.DesignationId = employees.DesignationId;

				response.StatusCode = ResponseStatus.Success;
				response.ResponseText = "EMPLOYEE UPDATED SUCCESSFULLY";
			}

			await _entity.SaveChangesAsync();
			return response;
		}

		public async Task<Response> DeleteEmployee(int id)
		{
			var res = new Response();

			var employee = await _entity.tbl_Employees.FirstOrDefaultAsync(x => x.Id == id);

			if (employee == null)
			{
				res.StatusCode = ResponseStatus.Failed;
				res.ResponseText = "EMPLOYEE NOT FOUND";
				return res;
			}

			_entity.tbl_Employees.Remove(employee);

			await _entity.SaveChangesAsync();

			res.StatusCode = ResponseStatus.Success;
			res.ResponseText = "EMPLOYEE DELETED SUCCESSFULLY";

			return res;
		}


	}
}
