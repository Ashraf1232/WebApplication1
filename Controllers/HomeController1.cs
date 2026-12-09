using Microsoft.AspNetCore.Mvc;
using WebApplication1.AppCode.InterFace;
using WebApplication1.AppCode.MiddleLayer;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class HomeController1 : Controller
	{
		private readonly IEmployee1 _employee1;

		public HomeController1(IEmployee1 employee1)
		{
			_employee1 = employee1;
		}

		public IActionResult Employee()
		{
			return View();
		}
		public async Task<IActionResult> GetEmployee(int employeesId)
		{
			var result = await _employee1.GetEmployees(employeesId);
			return PartialView(result);
		}
		public async Task<IActionResult> AddOrUpdateEmployee(Employees employees)
		{
			var response = new Response();
			response = await _employee1.AddOrUpdateEmployees(employees);
			return View(response);
		}
		public async Task<IActionResult> DeleteEmployee(int employeeId)
		{
			var response = new Response();
			response = await _employee1.DeleteEmployees(employeeId);
			return View(response);
		}
	}
}
