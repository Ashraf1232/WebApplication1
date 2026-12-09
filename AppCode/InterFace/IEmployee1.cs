using WebApplication1.Models;

namespace WebApplication1.AppCode.InterFace
{
	public interface IEmployee1
	{
		Task<IEnumerable<Employees>> GetEmployees(int employeesId);
		Task<Response> AddOrUpdateEmployees(Employees employees);
		Task<Response> DeleteEmployees(int Id);
	}
}
