using API.LMS.Data;
using LMS.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.LMS.Controllers;

// Handles course listing and basic CRUD — ISSUE-52
[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly DataStore _store;

    public CoursesController(DataStore store)
    {
        _store = store;
    }

    // GET /api/courses or /api/courses?instructorId=1
    [HttpGet]
    public IActionResult GetAll([FromQuery] int? instructorId)
    {
        var courses = instructorId.HasValue
            ? _store.Courses.Where(c => c.Instructor.Id == instructorId.Value).ToList()
            : _store.Courses;

        return Ok(courses);
    }

    // GET /api/courses/1
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var course = _store.Courses.Find(c => c.Id == id);
        if (course == null) return NotFound();
        return Ok(course);
    }

    // POST /api/courses
    [HttpPost]
    public IActionResult Create([FromBody] CourseDto dto)
    {
        var instructor = _store.Instructors.Find(i => i.Id == dto.InstructorId);
        if (instructor == null) return BadRequest("Instructor not found");

        var course = new Course(dto.Code, dto.Name, dto.Description, dto.Semester, dto.Section, instructor);
        course.Id = _store.NextCourseId();
        _store.Courses.Add(course);
        _store.Save();
        return CreatedAtAction(nameof(Get), new { id = course.Id }, course);
    }

    // PUT /api/courses/1
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] CourseDto dto)
    {
        var course = _store.Courses.Find(c => c.Id == id);
        if (course == null) return NotFound();

        course.Code = dto.Code;
        course.Name = dto.Name;
        course.Description = dto.Description;
        course.Semester = dto.Semester;
        course.Section = dto.Section;

        if (course.Instructor.Id != dto.InstructorId)
        {
            var instructor = _store.Instructors.Find(i => i.Id == dto.InstructorId);
            if (instructor != null) course.Instructor = instructor;
        }

        _store.Save();
        return Ok(course);
    }

    // DELETE /api/courses/1
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var course = _store.Courses.Find(c => c.Id == id);
        if (course == null) return NotFound();

        _store.Courses.Remove(course);
        _store.Save();
        return NoContent();
    }

    // PUT /api/courses/1/roster — enroll a student
    [HttpPut("{id}/roster/{studentId}")]
    public IActionResult EnrollStudent(int id, int studentId)
    {
        var course = _store.Courses.Find(c => c.Id == id);
        if (course == null) return NotFound("Course not found");

        var student = _store.Students.Find(s => s.Id == studentId);
        if (student == null) return NotFound("Student not found");

        if (!course.Roster.Any(s => s.Id == studentId))
        {
            course.Roster.Add(student);
            _store.Save();
        }

        return Ok();
    }

    // DELETE /api/courses/1/roster/2 — remove a student
    [HttpDelete("{id}/roster/{studentId}")]
    public IActionResult UnenrollStudent(int id, int studentId)
    {
        var course = _store.Courses.Find(c => c.Id == id);
        if (course == null) return NotFound();

        course.Roster.RemoveAll(s => s.Id == studentId);

        // also remove their submissions for this course
        foreach (var assignment in course.Assignments)
            assignment.Submissions.RemoveAll(s => s.StudentId == studentId);

        _store.Save();
        return NoContent();
    }

    // GET /api/courses?studentId=1 — courses a student is enrolled in
    [HttpGet("student/{studentId}")]
    public IActionResult GetForStudent(int studentId)
    {
        var courses = _store.Courses
            .Where(c => c.Roster.Any(s => s.Id == studentId))
            .ToList();
        return Ok(courses);
    }
}

public record CourseDto(string Code, string Name, string Description, string Semester, string Section, int InstructorId);
