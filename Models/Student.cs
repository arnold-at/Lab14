using System.ComponentModel.DataAnnotations;
namespace Laboratorio14.Entities;

public class Student
{
    [Key] public int IdStudent { get; set; }
    public int IdGrade { get; set; }
    [StringLength(45)] public string FirstName { get; set; } = string.Empty;
    [StringLength(45)] public string LastName { get; set; } = string.Empty;
    [StringLength(45)] public string Phone { get; set; } = string.Empty;
    [StringLength(45)] public string Email { get; set; } = string.Empty;
    public bool Active { get; set; } = true;
    public Grade? Grade { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}