using Laboratorio14.Entities;
using Microsoft.EntityFrameworkCore;
namespace Laboratorio14.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Student>().HasOne(s => s.Grade).WithMany(g => g.Students)
            .HasForeignKey(s => s.IdGrade).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<Enrollment>().HasOne(e => e.Student).WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.IdStudent).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<Enrollment>().HasOne(e => e.Course).WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.IdCourse).OnDelete(DeleteBehavior.Restrict);

        // Eliminación lógica: las consultas solo devuelven registros activos
        mb.Entity<Course>().HasQueryFilter(x => x.Active);
        mb.Entity<Grade>().HasQueryFilter(x => x.Active);
        mb.Entity<Student>().HasQueryFilter(x => x.Active);
        mb.Entity<Enrollment>().HasQueryFilter(x => x.Active);
    }
}