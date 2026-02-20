using Azure.Messaging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MockInterviewQ_A.Model;
using MockInterviewQA.Model;
using MockInterviewQA.Model.Database;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MockInterviewQA.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly LoginDBContext _loginnDbcontext;
        private readonly JwtSettings _jwtSettings;        
        private readonly IConfiguration _configuration;

        public LoginController(LoginDBContext logindbcontext, IOptions<JwtSettings> jwtSettings, IConfiguration configuration)
        {
            this._loginnDbcontext = logindbcontext;
            _jwtSettings = jwtSettings.Value;            
            _configuration = configuration;
        }

        [Authorize]
        [HttpGet("dashboard")]
        public IActionResult GetSecureData()
        {
            return Ok("You are authorized!");
        }   

      /*  private string GenerateJwtToken(string username, string password, string category)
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
        }   */

      /*  [HttpPost("Login")]
        public IActionResult Login([FromBody] Login login)
        {
            var user = _loginnDbcontext.TblLogin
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
        }  */

        [HttpGet]  //view Data
        public async Task<IActionResult> GetLogin()
        {
            var TblLogin = await _loginnDbcontext.TblLogin.ToListAsync();
            return Ok(TblLogin);
        }

        [HttpPost("CreateLogin")] //Insert Data
       // [HttpPost] //Insert Data
        public async Task<IActionResult> CreateLogin([FromBody] Login lgn)
        {
            //lgn.id = new Guid();            
            lgn.id = Guid.NewGuid();
            _loginnDbcontext.TblLogin.Add(lgn);
            await _loginnDbcontext.SaveChangesAsync();
            return Ok(lgn);                                 
        }              

        [HttpPut]   //Update Data
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateLogin([FromRoute] Guid id, [FromBody] Login lgn)
        {
            var login = await _loginnDbcontext.TblLogin.FirstOrDefaultAsync(a => a.id == id);
            if (login != null)
            {
                login.username = lgn.username;  login.password = lgn.password;   login.category = lgn.category;login.usernumber = lgn.usernumber;
               await _loginnDbcontext.SaveChangesAsync();
                return Ok(login);                      
            }
             else
            {
              return NotFound("incorrect UN or PW");
                
            }
        }

        [HttpDelete]  //Delete Data
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteLogin([FromRoute] Guid id)
        {
            var login = await _loginnDbcontext.TblLogin.FirstOrDefaultAsync(a => a.id == id);
            if (login != null)
            {
                _loginnDbcontext.TblLogin.Remove(login);
                await _loginnDbcontext.SaveChangesAsync();
                return Ok(login);
            }
            else
            {
                return NotFound("incorrect UN or PW");
            }
        }        
    }
}

