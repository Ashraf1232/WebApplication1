using System.Data.Entity;
using System.Linq;
using WebApplication1.AppCode.Dapper;
using WebApplication1.AppCode.InterFace;
using WebApplication1.Models;

namespace WebApplication1.AppCode.MiddleLayer
{
	public class EntityBaseEmployee1 : IEntityBaseEmployee1
	{
		private readonly EntityDbContext _entity;

		public EntityBaseEmployee1(EntityDbContext entity)
		{
			_entity = entity;
		}

		public async Task<IEnumerable<Employees>> GetEmployees(int Id)
		{
			var result = await _entity.tbl_Employees.Where(x => Id == 0 || x.Id == Id).ToListAsync();
			return result ?? Enumerable.Empty<Employees>();
		}

		public async Task<Response> AddOrUpdateEmployess(Employees employees) 
		{
			var response = new Response();

			if (employees.Id == 0)
			{
				await _entity.tbl_Employees.AddAsync(employees);
				response.StatusCode = ResponseStatus.Success;
				response.ResponseText = "Added";
			}
			else
			{
				var data = await _entity.tbl_Employees.FirstOrDefaultAsync(x => x.Id == employees.Id);

				if (data == null)
				{
					response.StatusCode = ResponseStatus.Failed;
					response.ResponseText = "No data Found!!";
				}

				data.Name = employees.Name;
				data.Email = employees.Email;

				response.StatusCode = ResponseStatus.Success;
				response.ResponseText = "Updated";

			}

			await _entity.SaveChangesAsync();
			return response;
		}


	}
}
