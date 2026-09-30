using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("students")]
public class StudentsController : ControllerBase
{
    private readonly List<Student> students;

    public StudentsController(List<Student> students)
    {
        this.students = students;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(students);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var check = students.FirstOrDefault(n => n.Id == id);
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
        students.Add(student);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }


    [HttpPut("{id}")]
    public IActionResult Update(int id, Student student)
    {
        var check = students.FirstOrDefault(n => n.Id == id);

        if (check != null)
        {
            students.Remove(check);
            Student newStudent = new Student(id, student.Name, student.StudentNumber);
            students.Add(newStudent);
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
        var check = students.FirstOrDefault(n => n.Id == id);

        if (check != null)
        {
            students.Remove(check);
            return Ok(check);
        }
        else
        {
            return NotFound();
        }
    }

}
