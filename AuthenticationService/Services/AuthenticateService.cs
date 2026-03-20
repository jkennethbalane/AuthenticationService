using AcademyPortal.Repository;
using AcademyPortal.Services;
using AuthenticationService.Authenticate;
using AuthenticationService.Models;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Npgsql;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AuthenticationService.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterUser(string username, string password, string email, string mobileNumber, User_Role role);
        Task<JWT_Tokens> LoginUser(string username, string password);
        string RefreshToken(string refreshToken);
    }

    public class AuthService(IEncryptionService _encryptionService, IAuthRepository _authRepository, IJWTService _jwtService) : IAuthService
    {
        public async Task<bool> RegisterUser(string username, string password, string email, string mobileNumber,User_Role role)
        {
            string encryptedPassword = _encryptionService.EncryptPassword(password);
            return await _authRepository.RegisterUser(username, encryptedPassword, email, mobileNumber, role);
        }
        public async Task<JWT_Tokens> LoginUser(string username, string password)
        {
            string encryptedPassword = _encryptionService.EncryptPassword(password);
            User? userLoggedIn = await _authRepository.LoginUser(username, encryptedPassword);
            if ( userLoggedIn != null)
            {
                string access_token = _jwtService.GenerateAccessToken(userLoggedIn.identity_id.ToString(), userLoggedIn.role);
                string refresh_token = _jwtService.GenerateRefreshToken(userLoggedIn.identity_id.ToString(), userLoggedIn.role);
                JWT_Tokens tok = new JWT_Tokens
                {
                    access_token = access_token,
                    refresh_token = refresh_token,
                };

                return tok;
            }
            throw new Exception("Invalid Credentials");
        }

        public string RefreshToken(string refreshToken)
        {
            (string identity_id, string role) = _jwtService.ValidateToken(refreshToken);
            if(!String.IsNullOrEmpty(identity_id))
            {
                return _jwtService.GenerateAccessToken(identity_id, role);
            }
            throw new UnauthorizedAccessException("Invalid Token");
        }
    }
}
