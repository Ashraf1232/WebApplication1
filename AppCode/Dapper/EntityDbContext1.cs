using Microsoft.EntityFrameworkCore;
using System.Data.Entity;
using WebApplication1.Models;

namespace WebApplication1.AppCode.Dapper
{
	public class EntityDbContext1 :DbContext
	{
		public EntityDbContext1(DbContextOptions<EntityDbContext1> options) : base(options)
		{

		}

		public DbSet<Employees> tbl_Employee { get; set; };


	}

}
