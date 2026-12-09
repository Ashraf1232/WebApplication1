using System.Data;
using System.Data.Common;

namespace WebApplication1.AppCode.InterFace
{
	public interface IDapperService
	{
		Task<T> GetAsync<T>(string sp, object param = null, CommandType commandType = CommandType.Text);
		Task<IEnumerable<T>> AllGetAsync<T>(string sp, object param = null, CommandType commandType = CommandType.StoredProcedure);
	}
}
