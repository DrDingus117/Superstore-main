using api.Models;
using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IDatabaseService _db;

    public StudentController(IDatabaseService db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetStudents()
    {
        return Ok(_db.GetStudents());
    }

    [HttpGet("{id}")]
    public IActionResult GetStudent(int id)
    {
        var student = _db.GetStudentById(id);
        return student == null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public IActionResult AddStudent(Student student)
    {
        _db.AddStudent(student);
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult UpdateStudent(int id, Student student)
    {
        _db.UpdateStudent(id, student);
        return Ok();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteStudent(int id)
    {
        _db.DeleteStudent(id);
        return Ok();
    }
}