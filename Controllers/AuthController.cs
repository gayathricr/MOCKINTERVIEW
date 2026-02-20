using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MockInterviewQ_A.Model;
using MockInterviewQA.Model;
using MockInterviewQA.Model.Database;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MockInterviewQ_A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtSettings _jwtSettings;
        private readonly LoginDBContext _loginDBContext;
        private readonly IConfiguration _configuration;

        
        public AuthController(IOptions<JwtSettings> jwtSettings, LoginDBContext loginDBContext, IConfiguration configuration)
        {
            _jwtSettings = jwtSettings.Value;
            _loginDBContext = loginDBContext;
            _configuration = configuration;
        }
        
        [Authorize]
        [HttpGet("dashboard")]
        public IActionResult GetSecureData()
        {
            return Ok("You are authorized!");
        }
        private string GenerateJwtToken(string username, string password, string category)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(ClaimTypes.Name, username),
        new Claim(ClaimTypes.Name, password),
        new Claim("Category", category) // Optional custom claim
    };

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
                
        [HttpPost("Login")]
        public IActionResult Login([FromBody] Login login)
        {
            var user = _loginDBContext.TblLogin
                .SingleOrDefault(u => u.username == login.username
                                   && u.password == login.password
                                   && u.category == login.category);

            if (user == null)
            {
                return Unauthorized("Invalid credentials.");
            }

            //var token = GenerateJwtToken(user);
            var token = GenerateJwtToken(user.username, user.password, user.category); // ✅ correct
            return Ok(new { token, message = "Login Successfully" });
        }

        [HttpPost("Register")]
        public IActionResult Rgister([FromBody] Login login)
        {
            if (_loginDBContext.TblLogin.Any(u => u.username == login.username))
            {
                //return BadRequest("User already exists.");
                return BadRequest(new { message = "User Already Exists" });
            }

            _loginDBContext.TblLogin.Add(login);
            _loginDBContext.SaveChanges();
            //return Ok("User registered successfully.");
            return Ok(new { message = "User Registered Successfully" });
        }

        [HttpPost("SignUp")]
        public IActionResult SignUp([FromBody] Login login)
        {
            // Optional: check if the user already exists
            var existingUser = _loginDBContext.TblLogin
                .FirstOrDefault(u => u.username == login.username);

            if (existingUser != null)
            {
                return Conflict("Username already taken.");
            }

            _loginDBContext.TblLogin.Add(login);
            _loginDBContext.SaveChanges();
            return Ok(new { message = "User registered successfully" });
        }
    }
}

/* [HttpPost("Login")]
         public IActionResult Login([FromBody] Login lgn)
         {
             Console.WriteLine($"Username: {lgn.username}, Password: {lgn.password}, Category: {lgn.category}");
             // Fake user validation
             if (lgn.username == "Admin" && lgn.password == "admin123" && lgn.category == "Admin")
             {
                 var token = GenerateJwtToken(lgn.username, lgn.password, lgn.category);
                 return Ok(new { token });
             }

             return Unauthorized("Invalid credentials");
         }   */

