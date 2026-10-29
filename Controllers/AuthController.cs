using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext context;
    private readonly IConfiguration configuration;
    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        this.context = context;
        this.configuration = configuration;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterDto dto)
    {
        if (context.Users.Any(s => s.Username == dto.Username))
        {
            return BadRequest("Bu kullanıcı adı zaten kayıtlı.");
        }
        else
        {
            var hasher = new PasswordHasher<User>();
            User geciciUser = new User(dto.Username, "");
            var hashedPassword = hasher.HashPassword(geciciUser, dto.Password);
            var user = new User(dto.Username, hashedPassword);
            context.Users.Add(user);
            context.SaveChanges();
            return Ok(user);
        }
    }
    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var user = context.Users.FirstOrDefault(u => u.Username == dto.Username);
        if (user == null)
        {
            return BadRequest("Kullanıcı bulunamadı.");
        }
        else
        {
            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Success)
            {
                var returnResult= GenerateToken(user);
                return Ok(returnResult); 
            }
            else
            {
                return Unauthorized();
            }
        }
    }
    private string GenerateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
        issuer: configuration["Jwt:Issuer"],
        claims: claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: creds
    );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}