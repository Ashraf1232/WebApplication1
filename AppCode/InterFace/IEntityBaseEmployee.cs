using WebApplication1.Models;

namespace WebApplication1.AppCode.InterFace
{
	public interface IEntityBaseEmployee
	{
		Task<IEnumerable<Employees>> GetEmployee(int Id);
		Task<Response> AddOrUpdateEmployee(Employees employees);
		Task<Response> DeleteEmployee(int id);
	}
}
