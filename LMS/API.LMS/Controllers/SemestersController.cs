using API.LMS.Data;
using LMS.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.LMS.Controllers;

// Manages semester start/stop dates — ISSUE-54
[ApiController]
[Route("api/[controller]")]
public class SemestersController : ControllerBase
{
    private readonly DataStore _store;

    public SemestersController(DataStore store)
    {
        _store = store;
    }

    // GET /api/semesters
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_store.Semesters.OrderBy(s => s.StartDate).ToList());
    }

    // GET /api/semesters/1
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var semester = _store.Semesters.Find(s => s.Id == id);
        if (semester == null) return NotFound();
        return Ok(semester);
    }

    // POST /api/semesters
    [HttpPost]
    public IActionResult Create([FromBody] SemesterDto dto)
    {
        var semester = new Semester(dto.Name, dto.StartDate, dto.EndDate);
        semester.Id = _store.NextSemesterId();
        _store.Semesters.Add(semester);
        _store.Save();
        return CreatedAtAction(nameof(Get), new { id = semester.Id }, semester);
    }

    // PUT /api/semesters/1
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] SemesterDto dto)
    {
        var semester = _store.Semesters.Find(s => s.Id == id);
        if (semester == null) return NotFound();

        semester.Name = dto.Name;
        semester.StartDate = dto.StartDate;
        semester.EndDate = dto.EndDate;
        _store.Save();
        return Ok(semester);
    }

    // DELETE /api/semesters/1
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var removed = _store.Semesters.RemoveAll(s => s.Id == id);
        if (removed == 0) return NotFound();
        _store.Save();
        return NoContent();
    }
}

public record SemesterDto(string Name, DateTime StartDate, DateTime EndDate);
