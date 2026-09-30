var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();

app.MapGet("/hello", () => "Hello, Welcome!");

app.MapGet("/hello/{name}", (string name) => $"Hello {name}, Welcome!");

app.MapPost("/students", (Student student) => student);

app.Run();
record Student(string Name, int StudentNumber);
