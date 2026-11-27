namespace Laboratorio14.Requests;

public class IdRequest { public int Id { get; set; } }
public class CourseItem { public int IdCourse { get; set; } }



public class CourseInsertRequest { public string Name { get; set; } = string.Empty; public int Credit { get; set; } }
public class GradeInsertRequest { public string Name { get; set; } = string.Empty; public string Description { get; set; } = string.Empty; }



public class StudentInsertRequest
{
    public int IdGrade { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class StudentContactRequest { public int Id { get; set; } public string Phone { get; set; } = string.Empty; public string Email { get; set; } = string.Empty; }
public class StudentPersonalRequest { public int Id { get; set; } public string FirstName { get; set; } = string.Empty; public string LastName { get; set; } = string.Empty; }

public class StudentData
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}


public class StudentListByGradeRequest { public int IdGrade { get; set; } public List<StudentData> Students { get; set; } = new(); }
public class CourseDeleteListRequest { public List<IdRequest> Courses { get; set; } = new(); }
public class EnrollRequest { public int IdStudent { get; set; } public List<CourseItem> Courses { get; set; } = new(); }