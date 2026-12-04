using FinanceTrackerApi.Data;
using FinanceTrackerApi.DTOs;
using FinanceTrackerApi.Models;

using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FinanceTrackerApi.Controllers
{
    public class AuthController: ControllerBase
    {
        public AppDbContext _context;
        public IConfiguration _configuration;
        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        //Kayir olma ve konrol....
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] AuthDto dto)
        {
            var userExists = await _context.User.AnyAsync(u => u.Username == dto.Username);
            if (userExists)
            {
                return BadRequest("Username alreday exists"); //Kullanici hali hazirda bulundu..
            }


            var user = new User
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.User.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User registered successfully" }); //Bsariyla kayit olundu..
        }


        //Giris yapma ve kontrol
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] AuthDto dto)
        {

            var user = await _context.User.FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return Unauthorized("Kullanıcı adı veya şifre hatalı.");
            }

            //Dogrulama basariyla Jwt uret ve dondur..
            var token = GenerateJwtToken(user);
            return Ok(new { token });
        }

        //3.Token Uretme (Yardimci Metot)
        private string GenerateJwtToken(User user)
        {

            //Token icine gomulecek kullanici bilgileri
            var clamins = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username)
            };

            //Simdide tokenimiz byt dizisine cevircez UTF8.GetBytes() metodu ile
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //Tokenin ozelliklerini tanimlariz. kimin urettigi kimin kullicagi....
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: clamins,
                expires: DateTime.Now.AddHours(2), //2 saatligine gecerli
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token); //Tokeni string olarak dondurur.
        }
    }
}
