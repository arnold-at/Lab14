using System.ComponentModel.DataAnnotations;
namespace Laboratorio14.Entities;

public class Enrollment
{
    [Key] public int IdEnrollment { get; set; }
    public int IdStudent { get; set; }
    public int IdCourse { get; set; }
    public DateTime Date { get; set; }
    public bool Active { get; set; } = true;
    public Student? Student { get; set; }
    public Course? Course { get; set; }
}