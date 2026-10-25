using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<List<Student>>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.Use(async (context, next) =>
{
    Console.WriteLine($"İstek geldi: {context.Request.Method} {context.Request.Path}");
    
    await next();   // ← burada "bir sonraki kapıya" geçiliyor (Controller'a kadar gidiyor)
    
    Console.WriteLine($"İstek tamamlandı: {context.Response.StatusCode}");
});

app.UseHttpsRedirection();

app.MapGet("/hello", () => "Hello, Welcome!");

app.MapGet("/hello/{name}", (string name) => $"Hello {name}, Welcome!");

app.MapControllers();
app.Run();
public record Student(string Name, int StudentNumber, int Id = 0);
public record CreateStudentDto(string Name, int StudentNumber);
public record UpdateStudentDto(string Name, int StudentNumber);
