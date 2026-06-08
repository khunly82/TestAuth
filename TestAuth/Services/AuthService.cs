using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using System.Text;

namespace TestAuth.Services
{
    public class AuthService(IConfiguration config)
    {
        public string Login(string email, string password)
        {
            if(email == "lykhun@gmail.com" && password == "Test1234=")
            {
                return CreateToken(42, "lykhun@gmail.com", "admin");
            }
            throw new AuthenticationException();
        }


        private string CreateToken(int id, string email, string role)
        {
            var handler = new JwtSecurityTokenHandler();

            return handler.WriteToken(new JwtSecurityToken(
                config["Jwt:Issuer"],
                null,
                [
                    new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Role, role),
                ],
                DateTime.Now,
                DateTime.Now.AddDays(3),
                new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                    config["Jwt:Secret"] ?? throw new Exception("Jwt config is missing")
                )), SecurityAlgorithms.HmacSha256)
            ));
        }
    }
}
