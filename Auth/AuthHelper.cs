using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TestProject.Models;

namespace TestProject.Auth
{
    public class AuthHelper(IConfiguration config)
    {
        public string GenerateToken(User user)
        {
            string key = config["JWT:key"]!;

            SigningCredentials credentials =
                new SigningCredentials(GetSymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256);

            List<Claim> claims =
                [
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name)
                ];

            JwtSecurityToken jwt = new JwtSecurityToken(
                issuer: config["JWT:issuer"],
                audience: config["JWT:audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }

        public static SymmetricSecurityKey GetSymmetricSecurityKey(string key) =>
            new(Encoding.UTF8.GetBytes(key));
    }
}
