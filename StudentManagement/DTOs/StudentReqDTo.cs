using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagement.DTOs
{
    public class StudentReqDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Course { get; set; }
        public decimal? Gpa { get; set; }
        public int? TotalMarks { get; set; }
    }

    public class StudentResDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Course { get; set; }
        public decimal? Gpa { get; set; }
        public int? TotalMarks { get; set; }
    }

    public class StudentDto
    {
        public List<StudentResDto> studentResDtos { get; set; }
        public int Total { get; set; }
    }

    public class CourseCountResDto
    {
        public string course { get; set; }
        public int studentcount { get; set; }
    }
    public class CourseAvgGpaDto
    {
        public string course { get; set; }
        public decimal? avarage_gpa { get; set; }
    }
}
