using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentManagement.DTOs;
using StudentManagement.Data;
using StudentManagement.Models;
using Microsoft.AspNetCore.Http;

namespace StudentManagement.Repository
{
    public class StudentService : IStudentService
    {
        private readonly StudentDbContext _context;
        public StudentService(StudentDbContext context)
        {
            _context = context;
        }
        public async Task<StudentDto> GetStudentByPagination(int pagenumber, int pagesize)
        {
            var query = _context.students.OrderBy(e => e.StudentId);
            var count = await query.CountAsync();
            var students = await query
                .AsNoTracking()
                .Skip((pagenumber - 1) * pagesize)
                .Take(pagesize)
                .Select(e => new StudentResDto
                {
                    StudentId = e.StudentId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Gpa = e.Gpa,
                    TotalMarks = e.TotalMarks,
                    DateOfBirth = e.DateOfBirth,
                    Course = e.Course,
                })
                .ToListAsync();
            return new StudentDto
            {
                studentResDtos = students,
                Total = count
            };
        }

        public async Task<Student> GetHighestMarkStudent()
        {
            var res = await _context.students
                       .AsNoTracking()
                       .OrderByDescending(e => e.TotalMarks)
                       .FirstOrDefaultAsync();
            return res;
        }

        public async Task<StudentDto> GetStudentByCourse(string course)
        {
            var normalized = (course ?? "").Replace(" ", "").ToLower();
            var count = await _context.students
                .Where(e => e.Course.Replace(" ", "").ToLower() == normalized).CountAsync();
            var res = await _context.students
                .Where(e => e.Course.Replace(" ", "").ToLower() == normalized)
                .Select(e => new StudentResDto
                {
                    StudentId = e.StudentId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Course = e.Course,
                    DateOfBirth = e.DateOfBirth,
                    TotalMarks = e.TotalMarks,
                    Gpa = e.Gpa,

                })
                .ToListAsync();
            return new StudentDto
            {
                studentResDtos = res,
                Total = count

            };
        }

        public async Task<Student> GetLowestMarkStudent()
        {
            var student = await _context.students
                .AsNoTracking()
                .OrderBy(e => e.TotalMarks)
                .FirstOrDefaultAsync();
            return student;
        }

        public async Task<StudentDto> SearchStudents(string searchterm, int pagenumber, int pagesize)
        {
            var normalized = (searchterm ?? "").Replace(" ", "").ToLower();
            var query = _context.students.OrderBy(e => e.StudentId)
                .Where(e => e.Email.Replace(" ", "").ToLower() == searchterm || e.FirstName.Replace(" ", "").ToLower() == searchterm);
            var count = await query.CountAsync();
            var students = await query
                .AsNoTracking()
                .Skip((pagenumber - 1) * pagesize)
                .Take(pagesize)
                .Select(e => new StudentResDto
                {
                    StudentId = e.StudentId,
                    Email = e.Email,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    TotalMarks = e.TotalMarks,
                    Gpa = e.Gpa,
                    Course = e.Course,
                    DateOfBirth = e.DateOfBirth
                })
                .ToListAsync();
            return new StudentDto
            {
                studentResDtos = students,
                Total = count
            };
        }

        public async Task<Student> GetStudentByEmail(string Email)
        {
            var res = await _context.students
                .Where(e => e.Email == Email)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return res;
        }

        public async Task<StudentDto> GetStudentsByGpaRange(decimal mingpa, decimal maxgpa)
        {
            var res = await _context.students
                .Where(e => e.Gpa >= mingpa && e.Gpa <= maxgpa)
                .Select(e => new StudentResDto
                {
                    StudentId = e.StudentId,
                    Email = e.Email,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Gpa = e.Gpa,
                    Course = e.Course,
                    TotalMarks = e.TotalMarks,
                    DateOfBirth = e.DateOfBirth
                })
                .ToListAsync();
            return new StudentDto
            {
                studentResDtos = res
            };

        }

        public async Task<StudentDto> GetStudentsByMarksRange(int minmarks, int maxmarks)
        {
            var res = await _context.students
                .Where(e => e.TotalMarks >= minmarks && e.TotalMarks <= maxmarks)
                .Select(e => new StudentResDto
                {
                    StudentId = e.StudentId,
                    Email = e.Email,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Gpa = e.Gpa,
                    Course = e.Course,
                    TotalMarks = e.TotalMarks,
                    DateOfBirth = e.DateOfBirth
                })
                .ToListAsync();
            return new StudentDto
            {
                studentResDtos = res
            };
        }

        public async Task<StudentDto> GetStudentsByBirthYear(int birthdate)
        {
            var res = await _context.students
                .Where(e => e.DateOfBirth.Value.Year == birthdate)
                 .Select(e => new StudentResDto
                 {
                     StudentId = e.StudentId,
                     Email = e.Email,
                     FirstName = e.FirstName,
                     LastName = e.LastName,
                     Gpa = e.Gpa,
                     Course = e.Course,
                     TotalMarks = e.TotalMarks,
                     DateOfBirth = e.DateOfBirth
                 })
                .ToListAsync();
            return new StudentDto
            {
                studentResDtos = res
            };
        }

        public async Task<StudentDto> GetTopStudentsByGpa(int count)
        {
            var res = await _context.students
                .OrderByDescending(e => e.Gpa)
                .Take(count)
                .Select(e => new StudentResDto
                {
                    StudentId = e.StudentId,
                    Email = e.Email,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Gpa = e.Gpa,
                    Course = e.Course,
                    TotalMarks = e.TotalMarks,
                    DateOfBirth = e.DateOfBirth
                })
                .ToListAsync();
            return new StudentDto
            {
                studentResDtos = res
            };
        }

        public async Task<StudentDto> GetTopStudentsByMarks(int count)
        {
            var res = await _context.students
                .AsNoTracking()
                .OrderByDescending(e => e.TotalMarks)
                .Take(count)
                .Select(e => new StudentResDto
                {
                    StudentId = e.StudentId,
                    Email = e.Email,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Course = e.Course,
                    DateOfBirth = e.DateOfBirth,
                    Gpa = e.Gpa,
                    TotalMarks = e.TotalMarks,

                })
                .ToListAsync();
            return new StudentDto
            {
                studentResDtos = res
            };
        }

        public async Task<int> GetTotalStudentCount()
        {
            var count = await _context.students.CountAsync();
            return count;
        }

        public async Task<List<CourseCountResDto>> GetStudentCountByCourse()
        {
            var student = await _context.students
                .AsNoTracking()
                .GroupBy(e => e.Course)
                .Select(e => new CourseCountResDto
                {
                    course = e.Key,
                    studentcount = e.Count()
                })
                .OrderBy(e => e.course)
                .ToListAsync();
            return student;
        }

        public async Task<List<CourseAvgGpaDto>> GetAverageGpaByCourse()
        {
            var res = await _context.students
                            .GroupBy(e => e.Course)
                            .Select(e => new CourseAvgGpaDto
                            {
                                course = e.Key,
                                avarage_gpa = e.Average(s => s.Gpa)
                            })
                            .ToListAsync();
            foreach (var item in res)
            {
                item.avarage_gpa = item.avarage_gpa.HasValue ? Math.Round(item.avarage_gpa.Value, 2) : (decimal?)null;
            }
            return res;


        }

        public async Task<List<string>> GetDistinctCourses()
        {
            var courses = await _context.students
                                        .AsNoTracking()
                                        .Where(e => e.Course != null)
                                        .Select(e => e.Course)
                                        .Distinct()
                                        .OrderBy(c => c)
                                        .ToListAsync();
            return courses;
        }

        public async Task<bool> IsEmailExists(string email)
        {
            var res = await _context.students.AnyAsync(e => e.Email.Replace(" ", "").ToLower() == email.Replace(" ", "").ToLower());
            return res;
        }

        public async Task<bool> IsStudentExists(int id)
        {
            var res = await _context.students.AnyAsync(e => e.StudentId == id);
            return res;
        }
    }
}
