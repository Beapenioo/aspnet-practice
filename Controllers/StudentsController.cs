using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("students")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext context;

    public StudentsController(AppDbContext context)
    {
        this.context = context;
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
    public IActionResult Create(Student student)
    {
        context.Students.Add(student);
        context.SaveChanges();
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }


    [HttpPut("{id}")]
    public IActionResult Update(int id, Student student)
    {
        var check = context.Students.FirstOrDefault(n => n.Id == id);

        if (check != null)
        {
            context.Students.Remove(check);
            Student newStudent = new Student(id, student.Name, student.StudentNumber);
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
