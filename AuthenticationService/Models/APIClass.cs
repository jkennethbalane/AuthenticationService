namespace AuthenticationService.Models
{
    public class ApiResponse<T>
    {
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public T? Data { get; set; }
    }
}
