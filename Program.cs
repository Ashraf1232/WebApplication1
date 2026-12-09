using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WebApplication1.AppCode.Dapper;
using WebApplication1.AppCode.InterFace;
using WebApplication1.AppCode.MiddleLayer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.TryAddScoped<IEmployee, Employee>();
builder.Services.TryAddScoped<IEmployee1, Employee1>();
builder.Services.TryAddScoped<IDapperService, DapperService>();
builder.Services.TryAddScoped<IDapperService1, DapperService1>();
builder.Services.TryAddScoped<IEntityBaseEmployee, EntityBaseEmployee>();

builder.Services.AddDbContext<EntityDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection")));


builder.Services.AddDbContext<EntityDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("")));



// Add Cors
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAll",
		builder =>
		{
			builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();

		}
	);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
//var Connectionstring = builder.Configuration.GetConnectionString("defaultConnection");
//var configurationBuilder = new ConfigurationBuilder()
//	.SetBasePath(Directory.GetCurrentDirectory())
//	.AddJsonFile($"appsettings.json", optional: false, reloadOnChange: true)
//	.AddEnvironmentVariables();
//if (builder.Environment.EnvironmentName == "Development")
//{
//	configurationBuilder.AddJsonFile("appsettings.Development.json", optional: false, reloadOnChange: true);
//}

//var configuration = configurationBuilder.Build();
//builder.Services.AddSingleton<IConfiguration>(configuration);

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

