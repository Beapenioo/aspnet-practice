using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<List<Student>>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "Beklenmeyen bir hata oluştu." });
    }
});

app.Use(async (context, next) =>
{
    Console.WriteLine($"İstek geldi: {context.Request.Method} {context.Request.Path}");

    await next();   // ← burada "bir sonraki kapıya" geçiliyor (Controller'a kadar gidiyor)

    Console.WriteLine($"İstek tamamlandı: {context.Response.StatusCode}");
});

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();


app.MapGet("/hello", () => "Hello, Welcome!");

app.MapGet("/hello/{name}", (string name) => $"Hello {name}, Welcome!");

app.MapControllers();
app.Run();
public record Student(string Name, int StudentNumber, int Id = 0);

public record CreateStudentDto(
    [Required, StringLength(50, MinimumLength = 2)] string Name,
    [Range(1, 10)] int StudentNumber
);

public record UpdateStudentDto(
    [Required, StringLength(50, MinimumLength = 2)] string Name,
    [Range(1, 10)] int StudentNumber
);
public record User(string Username, string PasswordHash, int Id = 0);

public record RegisterDto(
    [Required, StringLength(50, MinimumLength = 2)] string Username,
    [Required, StringLength(50, MinimumLength = 2)] string Password
);

public record LoginDto(
    [Required, StringLength(50, MinimumLength = 2)] string Username,
    [Required, StringLength(50, MinimumLength = 2)] string Password
);