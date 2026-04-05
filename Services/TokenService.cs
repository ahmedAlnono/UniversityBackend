using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using University.Models;
using University.Services.Interfaces;

namespace University.Services
{
    public class TokenService(IConfiguration configuration) : ITokenService
    {
        private readonly IConfiguration _configrations = configuration;

        public string GenerateStudentToken(Student user)
        {
            var tokenHandeler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configrations["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt key not found"));

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Name, user.FullName),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.Role,"Student"),
                // new("role", "Student"),
                // new("roles", "Student")

            };
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configrations["Jwt:DurationInMinutes"])),
                Issuer = _configrations["Jwt:Issuer"],
                Audience = _configrations["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256
                )
            };
            var token = tokenHandeler.CreateToken(tokenDescriptor);
            return tokenHandeler.WriteToken(token);
        }
        public string GenerateDoctorToken(Doctor user)
        {
            var tokenHandeler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configrations["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt key not found"));

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Name, user.FullName),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.Role,"Doctor"),

            };
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configrations["Jwt:DurationInMinutes"])),
                Issuer = _configrations["Jwt:Issuer"],
                Audience = _configrations["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256
                )
            };
            var token = tokenHandeler.CreateToken(tokenDescriptor);
            return tokenHandeler.WriteToken(token);
        }

        public string GenerateAdminToken(Admin user)
        {
            var tokenHandeler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configrations["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt key not found"));

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Name, user.FullName),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.Role,"Admin"),
                // new("role", "Admin"),
                // new("roles", "Admin")
            };
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configrations["Jwt:DurationInMinutes"])),
                Issuer = _configrations["Jwt:Issuer"],
                Audience = _configrations["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256
                )
            };
            var token = tokenHandeler.CreateToken(tokenDescriptor);
            return tokenHandeler.WriteToken(token);
        }


    }
}