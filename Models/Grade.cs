using System.ComponentModel.DataAnnotations;
namespace Laboratorio14.Entities;

public class Grade
{
    [Key] public int IdGrade { get; set; }
    [StringLength(45)] public string Name { get; set; } = string.Empty;
    [StringLength(45)] public string Description { get; set; } = string.Empty;
    public bool Active { get; set; } = true;
    public ICollection<Student> Students { get; set; } = new List<Student>();
}