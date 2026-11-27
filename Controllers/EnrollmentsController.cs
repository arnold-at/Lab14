using Laboratorio14.Data;
using Laboratorio14.Entities;
using Laboratorio14.Requests;
using Microsoft.AspNetCore.Mvc;
namespace Laboratorio14.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _context;
    public EnrollmentsController(AppDbContext context) { _context = context; }

    [HttpGet]
    public IActionResult Listar() =>
        Ok(_context.Enrollments.Select(e => new
        {
            e.IdEnrollment,
            Student = e.Student!.FirstName + " " + e.Student.LastName,
            Course = e.Course!.Name,
            e.Date
        }).ToList());

    // 10. Matricular
    [HttpPost("matricular")]
    public IActionResult Matricular([FromBody] EnrollRequest request)
    {
        if (!_context.Students.Any(s => s.IdStudent == request.IdStudent))
            return NotFound("Estudiante no encontrado.");

        var matriculados = new List<int>();
        var omitidos = new List<int>();

        foreach (var item in request.Courses)
        {
            bool cursoExiste = _context.Courses.Any(c => c.IdCourse == item.IdCourse);
            bool yaMatriculado = _context.Enrollments
                .Any(e => e.IdStudent == request.IdStudent && e.IdCourse == item.IdCourse);

            if (!cursoExiste || yaMatriculado) { omitidos.Add(item.IdCourse); continue; }

            _context.Enrollments.Add(new Enrollment
            {
                IdStudent = request.IdStudent,
                IdCourse = item.IdCourse,
                Date = DateTime.Now,
                Active = true
            });
            matriculados.Add(item.IdCourse);
        }

        _context.SaveChanges();
        return Ok(new { Matriculados = matriculados, Omitidos = omitidos });
    }
}