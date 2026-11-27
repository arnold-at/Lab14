using Laboratorio14.Data;
using Laboratorio14.Entities;
using Laboratorio14.Requests;
using Microsoft.AspNetCore.Mvc;
namespace Laboratorio14.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;
    public StudentsController(AppDbContext context) { _context = context; }

    [HttpGet]
    public IActionResult Listar() =>
        Ok(_context.Students.Select(s => new
        {
            s.IdStudent,
            s.FirstName,
            s.LastName,
            s.Phone,
            s.Email,
            s.IdGrade,
            Grade = s.Grade!.Name
        }).ToList());

    // 5. Insertar Estudiante
    [HttpPost("insertar")]
    public IActionResult Insertar([FromBody] StudentInsertRequest request)
    {
        if (!_context.Grades.Any(g => g.IdGrade == request.IdGrade))
            return BadRequest("El grado no existe.");

        var student = new Student
        {
            IdGrade = request.IdGrade,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone,
            Email = request.Email,
            Active = true
        };
        _context.Students.Add(student);
        _context.SaveChanges();
        return Ok(new { student.IdStudent, student.FirstName, student.LastName });
    }

    // 6. Actualizar Datos de Contacto
    [HttpPut("actualizar-contacto")]
    public IActionResult ActualizarContacto([FromBody] StudentContactRequest request)
    {
        var student = _context.Students.FirstOrDefault(s => s.IdStudent == request.Id);
        if (student == null) return NotFound("Estudiante no encontrado.");

        student.Phone = request.Phone;
        student.Email = request.Email;
        _context.SaveChanges();
        return Ok("Datos de contacto actualizados.");
    }

    // 7. Actualizar Datos Personales
    [HttpPut("actualizar-personales")]
    public IActionResult ActualizarPersonales([FromBody] StudentPersonalRequest request)
    {
        var student = _context.Students.FirstOrDefault(s => s.IdStudent == request.Id);
        if (student == null) return NotFound("Estudiante no encontrado.");

        student.FirstName = request.FirstName;
        student.LastName = request.LastName;
        _context.SaveChanges();
        return Ok("Datos personales actualizados.");
    }

    // 8. Insertar Lista de Estudiantes por grado
    [HttpPost("insertar-lista")]
    public IActionResult InsertarLista([FromBody] StudentListByGradeRequest request)
    {
        if (!_context.Grades.Any(g => g.IdGrade == request.IdGrade))
            return BadRequest("El grado no existe.");

        var students = request.Students.Select(s => new Student
        {
            IdGrade = request.IdGrade,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Phone = s.Phone,
            Email = s.Email,
            Active = true
        }).ToList();

        _context.Students.AddRange(students);
        _context.SaveChanges();
        return Ok($"{students.Count} estudiante(s) insertado(s) en el grado {request.IdGrade}.");
    }
}