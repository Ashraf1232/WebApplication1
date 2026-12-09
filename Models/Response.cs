namespace WebApplication1.Models
{
	public class Response
	{
		public Response()
		{
			this.StatusCode = ResponseStatus.Failed;
			this.ResponseText = "Something went wrong";
		}
		public ResponseStatus StatusCode {  get; set; } = ResponseStatus.Failed;
		public string ResponseText {  get; set; }
	}

	public enum ResponseStatus
	{
		Failed = -1,
		Success = 1,
		Pending = 2,
		info = 3,
		warning = 4,
		Expired = -2,
	}

}
