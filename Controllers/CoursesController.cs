using Laboratorio14.Data;
using Laboratorio14.Entities;
using Laboratorio14.Requests;
using Microsoft.AspNetCore.Mvc;
namespace Laboratorio14.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _context;
    public CoursesController(AppDbContext context) { _context = context; }

    [HttpGet]
    public IActionResult Listar() => Ok(_context.Courses.ToList());

    // 1. Insertar Curso
    [HttpPost("insertar")]
    public IActionResult Insertar([FromBody] CourseInsertRequest request)
    {
        var course = new Course { Name = request.Name, Credit = request.Credit, Active = true };
        _context.Courses.Add(course);
        _context.SaveChanges();
        return Ok(new { course.IdCourse, course.Name, course.Credit });
    }

    // 2. Eliminar Curso (lógico)
    [HttpDelete("eliminar")]
    public IActionResult Eliminar([FromBody] IdRequest request)
    {
        var course = _context.Courses.FirstOrDefault(c => c.IdCourse == request.Id);
        if (course == null) return NotFound("Curso no encontrado.");

        course.Active = false;
        foreach (var e in _context.Enrollments.Where(e => e.IdCourse == request.Id).ToList())
            e.Active = false;

        _context.SaveChanges();
        return Ok("Curso eliminado lógicamente.");
    }

    // 9. Eliminar Lista de Cursos (lógico)
    [HttpDelete("eliminar-lista")]
    public IActionResult EliminarLista([FromBody] CourseDeleteListRequest request)
    {
        var ids = request.Courses.Select(c => c.Id).ToList();
        var courses = _context.Courses.Where(c => ids.Contains(c.IdCourse)).ToList();
        if (courses.Count == 0) return NotFound("No se encontraron cursos.");

        foreach (var c in courses) c.Active = false;
        foreach (var e in _context.Enrollments.Where(e => ids.Contains(e.IdCourse)).ToList())
            e.Active = false;

        _context.SaveChanges();
        return Ok($"{courses.Count} curso(s) eliminado(s) lógicamente.");
    }
}