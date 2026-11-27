using Laboratorio14.Data;
using Laboratorio14.Entities;
using Laboratorio14.Requests;
using Microsoft.AspNetCore.Mvc;
namespace Laboratorio14.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradesController : ControllerBase
{
    private readonly AppDbContext _context;
    public GradesController(AppDbContext context) { _context = context; }

    [HttpGet]
    public IActionResult Listar() =>
        Ok(_context.Grades.Select(g => new { g.IdGrade, g.Name, g.Description }).ToList());

    // 3. Insertar Grado
    [HttpPost("insertar")]
    public IActionResult Insertar([FromBody] GradeInsertRequest request)
    {
        var grade = new Grade { Name = request.Name, Description = request.Description, Active = true };
        _context.Grades.Add(grade);
        _context.SaveChanges();
        return Ok(new { grade.IdGrade, grade.Name, grade.Description });
    }

    // 4. Eliminar Grado (lógico)
    [HttpDelete("eliminar")]
    public IActionResult Eliminar([FromBody] IdRequest request)
    {
        var grade = _context.Grades.FirstOrDefault(g => g.IdGrade == request.Id);
        if (grade == null) return NotFound("Grado no encontrado.");

        if (_context.Students.Any(s => s.IdGrade == request.Id))
            return BadRequest("No se puede eliminar: el grado tiene estudiantes activos.");

        grade.Active = false;
        _context.SaveChanges();
        return Ok("Grado eliminado lógicamente.");
    }
}