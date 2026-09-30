List<Student> students = new List<Student>();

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

app.MapGet("/students", () => students);

app.MapGet("/students/{id}", (int id) => students.FirstOrDefault(n => n.Id == id));

app.MapPost("/students", (Student student) => { 
students.Add(student); 
return student; });

app.MapPut("/students/{id}", (int id , Student student) => { 
    students.Remove(students.FirstOrDefault(n => n.Id == id)); 
    var updated = new Student(id, student.Name, student.StudentNumber);
    students.Add(updated);
    return updated;
    });

app.MapDelete("/students/{id}", (int id) => students.Remove(students.FirstOrDefault(n=> n.Id == id)));

app.Run();
record Student(int Id, string Name, int StudentNumber);
