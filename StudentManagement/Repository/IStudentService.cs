using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StudentManagement.Data;
using Microsoft.EntityFrameworkCore;
using StudentManagement.DTOs;
using StudentManagement.Models;

namespace StudentManagement.Repository
{
   public interface IStudentService 
    {
        Task<StudentDto> GetStudentByPagination(int pagenumber, int pagesize);
        Task<Student> GetHighestMarkStudent();

        Task<StudentDto> GetStudentByCourse(string course);
        Task<Student> GetLowestMarkStudent();

        Task<StudentDto> SearchStudents(string searchterm,int pagenumber,int pagesize);

        Task<Student> GetStudentByEmail(string Email);

        Task<StudentDto> GetStudentsByGpaRange(decimal mingpa, decimal maxgpa);
        Task<StudentDto> GetStudentsByMarksRange(int minmarks, int maxmarks);
        Task<StudentDto> GetStudentsByBirthYear(int birthdate);

        Task<StudentDto> GetTopStudentsByGpa(int count);
        Task<StudentDto> GetTopStudentsByMarks(int count);
        Task<int> GetTotalStudentCount();
        Task<List<CourseCountResDto>> GetStudentCountByCourse();

        Task<List<CourseAvgGpaDto>> GetAverageGpaByCourse();
        Task<List<string>> GetDistinctCourses();
        Task<bool> IsEmailExists(string email);
        Task<bool> IsStudentExists(int id);


    }
}
