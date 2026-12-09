namespace WebApplication1.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }

    public class Response1
    {
        public Response1()
        {
            this.StatusCode = ResponseStatus1.Failed;
            this.ResponseText = "SomeThing Went Wrong!!";

        }

		public ResponseStatus1 StatusCode { get; set; } = ResponseStatus1.Failed;
		public string ResponseText { get; set; }
    }


    public enum ResponseStatus1
    {
        Success = 1,
        Failed = -1
    }
  
 
 

}
