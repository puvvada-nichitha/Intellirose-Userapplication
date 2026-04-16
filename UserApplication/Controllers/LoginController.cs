using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserApplication.Models;
using UserApplication.Models.Login;

namespace UserApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LoginController : ControllerBase
    {
        private readonly ILoginRepository _loginRepo;
        private readonly IConfiguration _config;

        public LoginController(ILoginRepository loginRepo, IConfiguration config)
        {
            _loginRepo = loginRepo;
            _config = config;
        }

       
        [HttpGet]
     
        public async Task<IActionResult> Getall()
        {
            return Ok(await _loginRepo.Getall());

        }
        [Authorize]
        [HttpGet("{email}")]
        public async Task<IActionResult> GetallByEmail(string email)
        {
            return Ok(await _loginRepo.GetAllByEmail(email));
        }

     

        [AllowAnonymous]
        [HttpPost("authenticate")]
        
        public async Task<IActionResult> Authenticate([FromBody] LoginModel login)
        {
            var users = await _loginRepo.GetAllByEmail(login.Email);
            var user = users.FirstOrDefault();

            if (user == null || user.Password != login.Password)
            {
                return Unauthorized("Invalid email or password");
            }

          
            await _loginRepo.UpdateLoginDetails(1, login.Email);

            var token = GenerateJwtToken(user.Email);

            return Ok(new { token = token, email = user.Email });
        }

        private string GenerateJwtToken(string email)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:ExpiryMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create(LoginModel login)
        {
            var result = await _loginRepo.AddLoginDetails(login);

            return result ? NoContent() : NotFound();

        }

        [Authorize]
        [HttpPut("{email}")]
        public async Task<IActionResult> Update(string email, [FromBody] LoginModel login)
        {
            return Ok( await _loginRepo.UpdateLoginDetails(login.Active, email));

           
        }

        [Authorize]
        [HttpDelete]
        public async Task<IActionResult> Delete(string email)
        {
            var result = await _loginRepo.DeleteLoginDetails(email);

            return result? NoContent() : NotFound();
        }
    }
   
    }
