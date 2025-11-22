using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Task_new.DbContex.Task_new.DbContex;
using Task_new.Dtos.Auth;
using Task_new.Models;

namespace Task_new.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Task_newContex _context;
        public AuthController(Task_newContex context)
        {
            _context = context;
        }


        [HttpPost("Signup")]
        public IActionResult Signup(SignupDto signupDto)
        {
            try
            {
                var emailExists = _context.Users
                    .Any(x => x.Email.ToUpper() == signupDto.Email.ToUpper());

                if (emailExists)
                {
                    return BadRequest("Email already exists");
                }

                var usernameExists = _context.Users
                    .Any(x => x.UserName.ToUpper() == signupDto.UserName.ToUpper());

                if (usernameExists)
                {
                    return BadRequest("Username already exists");
                }

                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(signupDto.Password);

                // 4) إنشاء المستخدم الجديد
                var user = new User
                {
                    UserName = signupDto.UserName,
                    Email = signupDto.Email,
                    HashedPassword = hashedPassword
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                return Ok("User registered successfully.");

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }








        [HttpPost("Login")]

        public IActionResult Login(LoginDto loginDto)
        {
            try
            {
                var user = _context.Users
                    .FirstOrDefault(x => x.Email.ToUpper() == loginDto.Email.ToUpper());

                if (user == null)
                {
                    return BadRequest("user not found"); 
                }

                if (!BCrypt.Net.BCrypt.Verify(loginDto.Password,user.HashedPassword))
                {
                    return BadRequest("wrong password");  
                }

                var token = GenerateJwtToken(user);
                return Ok(token);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>(); //user info
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.UserName));
            claims.Add(new Claim(ClaimTypes.Email, user.Email));


            //secret key =WHAFWEI#!@$!!12312WQEOWRQEQW432\r\n
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("WHAFWEI#!@$!!12312WQEOWRQEQW432\r\n"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var sittingtoken = new JwtSecurityToken(

                claims: claims,
                signingCredentials: creds,
                expires: DateTime.Now.AddDays(1)




                );
            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.WriteToken(sittingtoken);


            return token;

        }
    


}



    }



