using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.AppCode.Dapper
{
	public class EntityDbContext : DbContext
	{
		public EntityDbContext(DbContextOptions<EntityDbContext> options) : base(options)
		{
		}

		public DbSet<Employees> tbl_Employees { get; set; }
	}
}



// Package Install
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.SqlServer;
//using Microsoft.EntityFramework;