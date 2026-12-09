namespace WebApplication1.Models
{
	public class Employees
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public decimal Mobile { get; set; }
		public decimal Salary { get; set; }
		//public DateTime EntryDate { get; set; }
		//public DateTime ModifyDate { get; set; }
		public int DesignationId { get; set; }
	}
}
