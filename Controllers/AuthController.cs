using Azure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SushiAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SushiAPI.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class AuthController (SakuraSushiContext _context): Controller
    {
        [HttpPost("SignIn")]
        public IActionResult SignIn(loginDto login)
        {
           var password = HashPassword(login.Password);
           var user = _context.Users.FirstOrDefault(user=>user.Username == login.Ussername && user.PasswordHash == password);

            if (user == null) return Unauthorized();
            

            var genToken = GenerateToken(user);


            return Ok(new
            {
               Token = genToken,
               ExpiredAt = DateTime.UtcNow.AddDays(1)

        });

        }
        [HttpGet("Me")]
        [Authorize]
        public IActionResult GetMe()
        {
            var getid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var convertid = Guid.TryParse(getid, out var resultId);
            var getUser = _context.Users.FirstOrDefault(user => user.Id == resultId);
            if(getUser == null) return Unauthorized();


            return Ok(new
            {
                getUser.Username,
                getUser.FullName,
                getUser.Email,
                getUser.PhoneNumber,
                getUser.Role
            });


        }
       
        private string GenerateToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("YOUR_JWT_SECRET_KEY"));
            var signinCreat = new SigningCredentials(
                securityKey, SecurityAlgorithms.HmacSha256);
            var tokenExpire = DateTime.UtcNow.AddDays(1);
            var setClaims = new[]
            {
                new Claim (ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role,user.Role)

            };

            var genToken = new JwtSecurityToken(
                signingCredentials:signinCreat,
                expires:tokenExpire,
                claims:setClaims);

            return new JwtSecurityTokenHandler().WriteToken(genToken);




        }

        private string HashPassword(string password)
        {
            var hashedBytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
        }
        
    }

    public class loginDto
    {
        public string Ussername {  get; set; }
        public string Password { get; set; }
    }
}
