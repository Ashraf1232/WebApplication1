using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.AppCode.InterFace;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmployee _employee;
        private readonly IEntityBaseEmployee _entity;
		public HomeController(IEmployee employee, IEntityBaseEmployee Entity)
        {
            _employee = employee;
			_entity = Entity;
		}

		[HttpGet]
		public async Task<IActionResult> Empolyee(int id)
		{
			var result = await _entity.GetEmployee(id);
			return View(result);
		}
		[HttpPost]
		public async Task<IActionResult> GetEmployee(int Id)
		{
			var result = await _entity.GetEmployee(Id);
			return PartialView(result);
		}

		[HttpPost]
		public async Task<IActionResult> GetEmployeeForEdit(int Id)
		{
			var result = await _entity.GetEmployee(Id);
			return Json(result);
		}

		public async Task<IActionResult> AddOrUpdateEmployee(Employees employee)
		{
			var res = new Response();

			if (string.IsNullOrEmpty(employee.Name))
			{
				res.StatusCode = ResponseStatus.Failed;
				res.ResponseText = "Please Enter Name First!!";
				return Json(res);
			}

			var result = await _entity.AddOrUpdateEmployee(employee);
			return Json(result);
		}

		public async Task<IActionResult> DeleteEmployee(int Id)
		{
			var result = await _entity.DeleteEmployee(Id);
			return Json(result);
		}


		#region Api Work

		[HttpGet]
		public async Task<IActionResult> GetEmployees()
		{
			var result = await _employee.GetEmployee(0);
			return Json(result);
		}

		[HttpPost]
		public async Task<IActionResult> AddOrUpdateEmployees([FromBody] Employees employee)
		{
			var res = new Response();

			if (string.IsNullOrEmpty(employee.Name))
			{
				res.StatusCode = ResponseStatus.Failed;
				res.ResponseText = "Please Enter Name First!!";
				return Json(res);
			}

			var result = await _employee.AddOrUpdateEmployee(employee);
			return Json(result);
		}

		[HttpGet]
		public async Task<IActionResult> GetEmployeeForEdits(int Id)
		{
			var result = await _employee.GetEmployee(Id);
			return Json(result);
		}

		[HttpPost]
		public async Task<IActionResult> DeleteEmployees(int Id)
		{
			var result = await _employee.DeleteEmployee(Id);
			return Json(result);
		}

		#endregion




		// Index 

		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}
		public IActionResult Privacy()
		{
			return View();
		}


		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
