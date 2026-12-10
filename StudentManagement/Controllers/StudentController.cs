using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;
using StudentManagement.DTOs;
using StudentManagement.Repository;

namespace StudentManagement.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentController : ControllerBase
    {

        private readonly StudentDbContext _context;
        private readonly IStudentService _studentservice;
        public StudentController(StudentDbContext context,IStudentService studentService)
        {
            _context = context;
            _studentservice = studentService;
        }

        [HttpGet("GetStudents")]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _context.students.AsNoTracking().ToListAsync();
            return Ok(new { 
            res = students
            });
        }

        [HttpGet("GetStudentById/{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _context.students.FindAsync(id);
            if(student == null)
            {
                return NotFound("Student Data Not Found");
            }
            return Ok(new
            {
                res = student
            });
        }


        [HttpPost("SaveStudent")]
        public async Task<IActionResult> SaveStudent(StudentReqDto dto)
        {
            var students = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Course = dto.Course,
                Gpa = dto.Gpa,
                TotalMarks = dto.TotalMarks,
                DateOfBirth = dto.DateOfBirth,
        };
            _context.students.Add(students);
           await _context.SaveChangesAsync();


            return Ok( new {
                res = students,
                message = "Student save successfully"
            });
        }

        [HttpPut("UpdateStudent/{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentReqDto dto)
        {
            var student = await _context.students.FindAsync(id);
            if(student == null)
            {
                return NotFound("student Not found ");
            }
            student.FirstName = dto.FirstName;
            student.LastName = dto.LastName;
            student.Email = dto.Email;
            student.Gpa = dto.Gpa;
            student.Course = dto.Course;
            student.TotalMarks = dto.TotalMarks;
            student.DateOfBirth = dto.DateOfBirth;
           await _context.SaveChangesAsync();

            return Ok(new{ 
            message = "students data updated successfully"
            });
        }

        [HttpDelete("DeleteStudent/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.students.FindAsync(id);
            if(student == null)
            {
                return NotFound("student not found");
            }
            _context.students.Remove(student);
            await _context.SaveChangesAsync();
            return Ok(new{ 
            message = "student record delete successfully"
            });
        }

        [HttpGet("GetStudentByPagination")]
        public async Task<IActionResult> GetStudentByPagination(int pagenumber,int pagesize)
        {
            var students = await _studentservice.GetStudentByPagination(pagenumber, pagesize);
            return Ok(new
            {
                res = students
            });
        }

        [HttpGet("GetHighestMarkStudent")]
        public async Task<IActionResult> GetHighestMarkStudent()
        {
            var emp = await _studentservice.GetHighestMarkStudent();
            return Ok(new
            {
                res = emp
            });
        }

        [HttpGet("GetStudentByDepartment")]
        public async Task<IActionResult> GetStudentByDepartment(string course)
        {
            var student = await _studentservice.GetStudentByCourse(course);
            return Ok(new
            {
            res = student
            });
        }

        [HttpGet("SearchStudents")]
        public async Task<IActionResult> SearchStudents(string searchterm,int pagenumber,int pagesize)
        {
            var res = await _studentservice.SearchStudents(searchterm, pagenumber, pagesize);
            return Ok(new {
                res = res
            });
        }

        [HttpGet("GetStudentByEmail")]
        public async Task<IActionResult> GetStudentByEmail(string email)
        {
            var res = await _studentservice.GetStudentByEmail(email);
            return Ok(new
            {
                res = res
             });
        }

        [HttpGet("GetStudentsByGpaRange")]
        public async Task<IActionResult> GetStudentsByGpaRange(decimal mingpa,decimal maxgpa)
        {
            var student = await _studentservice.GetStudentsByGpaRange(mingpa, maxgpa);
            return Ok(new{
            res = student
            });
        }

        [HttpGet("GetStudentsByBirthYear")]
        public async Task<IActionResult> GetStudentsByBirthYear(int birthyear)
        {
            var res = await _studentservice.GetStudentsByBirthYear(birthyear);
            return Ok(new{
                res = res
            });
        }

        [HttpGet("top-gpa")]
        public async Task<IActionResult> GetTopStudentsByGpa(int count)
        {
            var res = await _studentservice.GetTopStudentsByGpa(count);
            return Ok(new
            {
                res = res
            });
        }

        [HttpGet("GetTopStudentsByMarks")]
        public async Task<IActionResult> GetTopStudentsByMarks(int count)
        {
            var res = await _studentservice.GetTopStudentsByMarks(count);
            return Ok(new
            {
                res = res
            });
        }

        [HttpGet("GetTotalStudentCount")]
        public async Task<IActionResult> GetTotalStudentCount()
        {
            var total = await _studentservice.GetTotalStudentCount();
            return Ok(new
            {
                totalcount = total
            });
        }

        [HttpGet("average-gpa-by-course")]
        public async Task<IActionResult> GetAverageGpaByCourse()
        {
            var res = await _studentservice.GetAverageGpaByCourse();
            return Ok(new
            {
                res = res
            }) ;
        }

        [HttpGet("GetDistinctCourses")]
        public async Task<IActionResult> GetDistinctCourses()
        {
            var courses = await _studentservice.GetDistinctCourses();
            return Ok(new
            {
                res = courses
            });
        }
        [HttpGet("GetStudentCountByCourse")]
        public async Task<IActionResult> GetStudentCountByCourse()
        {
            var res = await _studentservice.GetStudentCountByCourse();
            return Ok(new { res = res });
        }

        [HttpGet("IsEmailExists")]
        public async Task<IActionResult> IsEmailExists(string email)
        {
            var exists = await _studentservice.IsEmailExists(email);
            return Ok(new { exists = exists });
        }

        [HttpGet("GetStudentsByMarksRange")]
        public async Task<IActionResult> GetStudentsByMarksRange(int minmarks, int maxmarks)
        {
            var res = await _studentservice.GetStudentsByMarksRange(minmarks, maxmarks);
            return Ok(new { res = res });
        }
    }
}
