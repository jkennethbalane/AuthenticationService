using System.Text.Json.Serialization;

namespace AuthenticationService.Models
{
    public enum User_Role
    {
        SUPERADMIN = 1,
        ADMIN = 2,
        USER = 3
    }
    public class JWT_Tokens
    {
        public required string access_token { get; set; }
        public required string refresh_token { get; set; }
    }

    public class User
    {
        public Guid identity_id { get; set; }
        public required string role { get; set; }
        public string? auth_username { get; set; }
        public string? auth_email { get; set; }
        public string? mobile_number { get; set; }
    }

    public class UserRegister
    {
        public required string username { get; set; }
        public required string password { get; set; }
        public required string email { get; set; }
        public required string mobile_number { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public required User_Role role { get; set; }
    }

    public class UserLogin
    {
        public required string username { get; set; }
        public required string password { get; set; }
    }
}
