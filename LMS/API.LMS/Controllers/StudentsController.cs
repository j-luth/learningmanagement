using API.LMS.Data;
using LMS.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.LMS.Controllers;

// Handles all student CRUD — ISSUE-51
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly DataStore _store;

    public StudentsController(DataStore store)
    {
        _store = store;
    }

    // GET /api/students or /api/students?q=alice
    // Optional search query filters by name or student code — ISSUE-53
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? q)
    {
        var students = string.IsNullOrWhiteSpace(q)
            ? _store.Students
            : _store.Students
                .Where(s => s.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                         || s.Code.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();

        return Ok(students);
    }

    // GET /api/students/5
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var student = _store.Students.Find(s => s.Id == id);
        if (student == null) return NotFound();
        return Ok(student);
    }

    // POST /api/students
    [HttpPost]
    public IActionResult Create([FromBody] StudentDto dto)
    {
        var student = new Student(dto.Name, dto.Code, dto.Classification);
        // Override the auto-assigned ID so we don't get collisions after reload
        student.Id = _store.NextStudentId();
        _store.Students.Add(student);
        _store.Save();
        return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
    }

    // PUT /api/students/5
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] StudentDto dto)
    {
        var student = _store.Students.Find(s => s.Id == id);
        if (student == null) return NotFound();

        student.Name = dto.Name;
        student.Code = dto.Code;
        student.Classification = dto.Classification;
        _store.Save();
        return Ok(student);
    }

    // DELETE /api/students/5
    // Removing a student also removes them from all course rosters and deletes their submissions
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var student = _store.Students.Find(s => s.Id == id);
        if (student == null) return NotFound();

        // clean up rosters and submissions across all courses
        foreach (var course in _store.Courses)
        {
            course.Roster.RemoveAll(s => s.Id == id);
            foreach (var assignment in course.Assignments)
                assignment.Submissions.RemoveAll(s => s.StudentId == id);
        }

        _store.Students.RemoveAll(s => s.Id == id);
        _store.Save();
        return NoContent();
    }
}

// Simple DTO so we don't have to deal with the ID field when creating/updating
public record StudentDto(string Name, string Code, string Classification);
