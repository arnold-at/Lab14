using System.ComponentModel.DataAnnotations;
namespace Laboratorio14.Entities;

public class Course
{
    [Key] public int IdCourse { get; set; }
    [StringLength(45)] public string Name { get; set; } = string.Empty;
    public int Credit { get; set; }
    public bool Active { get; set; } = true;
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}