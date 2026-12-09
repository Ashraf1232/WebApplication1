using System.Data;

namespace WebApplication1.AppCode.InterFace
{
	public interface IDapperService1
	{
		Task<T> GetAsync<T>(string sp, object param = null, CommandType commandType = CommandType.Text);
		Task<IEnumerable<T>> AllGetAsync<T>(string sp, object param = null, CommandType commandType = CommandType.Text);
	}
}
