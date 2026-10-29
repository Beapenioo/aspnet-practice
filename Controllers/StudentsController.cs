using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("students")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext context;
    private readonly ILogger<StudentsController> logger;

    public StudentsController(AppDbContext context, ILogger<StudentsController> logger)
    {
        this.context = context;
        this.logger = logger;
    }



    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(context.Students);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var check = context.Students.FirstOrDefault(n => n.Id == id);
        if (check == null)
        {
            return NotFound();
        }
        else
        {
            return Ok(check);
        }
    }

    [HttpPost]
    public IActionResult Create(CreateStudentDto dto)
    {
        var student = new Student(dto.Name, dto.StudentNumber);
        if (context.Students.Any(s => s.StudentNumber == dto.StudentNumber))
        {
            return BadRequest("Bu öğrenci numarası zaten kayıtlı.");
        }
        else
        {
            context.Students.Add(student);
            context.SaveChanges();
            logger.LogInformation("Yeni öğrenci eklendi: {Name}", student.Name);

            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }
    }


    [HttpPut("{id}")]
    public IActionResult Update(int id, UpdateStudentDto student)
    {
        var check = context.Students.FirstOrDefault(n => n.Id == id);

        if (check != null)
        {
            context.Students.Remove(check);
            Student newStudent = new Student(student.Name, student.StudentNumber, id);
            context.Students.Add(newStudent);
            context.SaveChanges();
            return Ok(newStudent);
        }
        else
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var check = context.Students.FirstOrDefault(n => n.Id == id);

        if (check != null)
        {
            context.Students.Remove(check);
            context.SaveChanges();
            return Ok(check);
        }
        else
        {
            return NotFound();
        }
    }
}
