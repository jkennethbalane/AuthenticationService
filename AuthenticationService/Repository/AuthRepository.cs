using AcademyPortal.Services;
using AuthenticationService.Models;
using Npgsql;
using System.Data;

namespace AcademyPortal.Repository
{
    public interface IAuthRepository
    {
        Task<List<User>> GetUsers();
        Task<User> GetUser(string username);
        Task<bool> RegisterUser(string username, string encryptedPassword, string email, string mobileNumber, User_Role role);
        Task<User?> LoginUser(string username, string password);
    }

    public class AuthRepository(ISqlService _sqlService) : IAuthRepository
    {
        public async Task<List<User>> GetUsers()
        {
            var users = await _sqlService.GetDapperData<User>("SELECT * FROM auth");
            return users.ToList();
        }

        public async Task<User> GetUser(string username)
        {
            var users = await _sqlService.GetDapperData<User>("SELECT * FROM auth WHERE auth_username = @username",
                new
                {
                    username
                }
            );
            return users.Single();
        }

        public async Task<bool> RegisterUser(string username, string encryptedPassword, string email, string mobileNumber, User_Role role)
        {
            try
            {
                Console.WriteLine(role);
                List<NpgsqlParameter> parameters = new List<NpgsqlParameter>()
                {
                    new NpgsqlParameter("username", username),
                    new NpgsqlParameter("password", encryptedPassword),
                    new NpgsqlParameter("email", email),
                    new NpgsqlParameter("mobileNumber", mobileNumber),
                    new NpgsqlParameter("role", (int)role)
                };
                int changes = await _sqlService.ExecuteCommand("""
                INSERT INTO auth(auth_username, auth_password, auth_email, auth_mobilenumber, auth_role)
                VALUES( @username, @password, @email, @mobileNumber, @role); 
                """, parameters);
                return changes == 1 ? true : false;
            }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                if (ex.ConstraintName == "uq_auth_username")
                    throw new Exception("Username already registered.");

                if (ex.ConstraintName == "uq_auth_mobile")
                    throw new Exception("Mobile number already registered.");

                if (ex.ConstraintName == "uq_auth_email")
                    throw new Exception("Email already registered.");

                throw new Exception("Something went wrong. Please Contact Administrator");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<User?> LoginUser(string username, string password)
        {
            var users = await _sqlService.GetDapperData<User>("SELECT *, r.name AS role FROM auth JOIN roles r ON auth_role = r.id WHERE auth_username = @username and auth_password = @password ",
                new
                {
                    username,
                    password
                }
            );
            if (users == null)
            {
                return null;
            }
            return users.SingleOrDefault();
        }
    }
}
