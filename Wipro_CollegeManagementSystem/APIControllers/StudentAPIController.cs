using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Repository;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.APIControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAPIController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ICourseRepository _courseRepository;

        public StudentAPIController(IStudentRepository studentRepository, ICourseRepository courseRepository)
        {
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
        }

        [HttpGet("ListStudents")]
        public ActionResult<IEnumerable<StudentDTO>> ListStudents()
        {
            var students = _studentRepository.GetStudents();
            var studentDTOs = students.Select(s => new StudentDTO
            {
                StudentId = s.StudentId,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth,
                Address = s.Address,
                PhoneNumber = s.PhoneNumber,
                Major = s.Major,
                //IsApproved = s.IsApproved,
                CourseDetails = s.Courses.Select(c => new CourseDTO
                {
                    Id = c.Id,
                    CourseName = c.CourseName,
                    CourseCode = c.CourseCode,
                    Description = c.Description,
                    Credits = c.Credits,
                    Department = c.Department
                }).ToList()
            });

            return Ok(studentDTOs);
        }

        [HttpGet("GetStudent/{id}")]
        public ActionResult<StudentDTO> GetStudent(int id)
        {
            var student = _studentRepository.GetStudent(id);
            if (student == null)
            {
                return NotFound(new { message = $"Student with ID {id} not found." });
            }

            var studentDTO = new StudentDTO
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                Address = student.Address,
                PhoneNumber = student.PhoneNumber,
                Major = student.Major,
                //IsApproved = student.IsApproved,
                CourseDetails = student.Courses.Select(c => new CourseDTO
                {
                    Id = c.Id,
                    CourseName = c.CourseName,
                    CourseCode = c.CourseCode,
                    Description = c.Description,
                    Credits = c.Credits,
                    Department = c.Department
                }).ToList()
            };

            return Ok(studentDTO);
        }

        [HttpPost("CreateStudent")]
        public IActionResult CreateStudent([FromBody] StudentDTOCreate model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var studentEntity = new Student
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Password = model.Password,
                DateOfBirth = model.DateOfBirth,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                Major = model.Major,
                Courses = new List<Course>()
                //IsApproved = false,
            };

            if (model.SelectedCourseIds != null && model.SelectedCourseIds.Any())
            {
                foreach (var courseId in model.SelectedCourseIds)
                {
                    var course = _courseRepository.GetCourse(courseId);
                    if (course != null)
                    {
                        studentEntity.Courses.Add(course);
                    }
                    else
                    {
                        return BadRequest(new { message = $"Course with ID {courseId} not found." });
                    }
                }
            }

            _studentRepository.InsertStudent(studentEntity);
            return Ok(new { message = "Student created successfully." });
        }


        [HttpPut("UpdateStudent")]
        public IActionResult UpdateStudent([FromBody] StudentDTOUpdate studentDTOupdate)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var student = _studentRepository.GetStudent(studentDTOupdate.StudentId);
            if (student == null)
            {
                return NotFound(new { message = $"Student with ID {studentDTOupdate.StudentId} not found." });
            }

            student.FirstName = studentDTOupdate.FirstName;
            student.LastName = studentDTOupdate.LastName;
            student.Email = studentDTOupdate.Email;
            student.Password = studentDTOupdate.Password;
            student.DateOfBirth = studentDTOupdate.DateOfBirth;
            student.Address = studentDTOupdate.Address;
            student.PhoneNumber = studentDTOupdate.PhoneNumber;
            student.Major = studentDTOupdate.Major;
            // Update courses
            var existingCourses = student.Courses.ToList();
            var updatedCourseIds = studentDTOupdate.Courses;

            // Remove courses not in the updated list
            var coursesToRemove = existingCourses.Where(c => !updatedCourseIds.Contains(c.Id)).ToList();
            foreach (var course in coursesToRemove)
            {
                student.Courses.Remove(course);
            }

            // Add new courses
            var coursesToAdd = _courseRepository.GetCoursesByIds(updatedCourseIds);
            foreach (var course in coursesToAdd)
            {
                if (!student.Courses.Contains(course))
                {
                    student.Courses.Add(course);
                }
            }

            _studentRepository.UpdateStudent(student);

            return Ok(new { message = "Student updated successfully." });
        }

        [HttpDelete("DeleteStudent/{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _studentRepository.GetStudent(id);
            if (student == null)
            {
                return NotFound(new { message = $"Student with ID {id} not found." });
            }

            _studentRepository.DeleteStudent(id);
            return Ok(new { message = "Student deleted successfully." });
        }

        [HttpGet("GetStudentsByCourse/{courseId}")]
        public ActionResult<IEnumerable<StudentDTO>> GetStudentsByCourse(int courseId)
        {
            var students = _studentRepository.GetStudentsByCourse(courseId);
            if (students == null || !students.Any())
            {
                return NotFound(new { message = "No students found for this course" });
            }

            var studentDTOs = students.Select(s => new StudentDTO
            {
                StudentId = s.StudentId,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth,
                Address = s.Address,
                PhoneNumber = s.PhoneNumber,
                Major = s.Major,
            });

            return Ok(studentDTOs);
        }

        //[HttpGet("GetPendingStudents")]
        //public ActionResult<IEnumerable<StudentDTO>> GetPendingStudents()
        //{
        //    var students = _studentRepository.GetPendingStudents();
        //    var studentDTOs = students.Select(s => new StudentDTO
        //    {
        //        StudentId = s.StudentId,
        //        FirstName = s.FirstName,
        //        LastName = s.LastName,
        //        Email = s.Email,
        //        DateOfBirth = s.DateOfBirth,
        //        Address = s.Address,
        //        PhoneNumber = s.PhoneNumber,
        //        Major = s.Major,
        //        IsApproved = s.IsApproved,
        //        Courses = s.Courses.Select(c => new CourseDTO
        //        {
        //            Id = c.Id,
        //            CourseName = c.CourseName,
        //            CourseCode = c.CourseCode,
        //            Description = c.Description,
        //            Credits = c.Credits,
        //            Department = c.Department
        //        }).ToList()
        //    });

        //    return Ok(studentDTOs);
        //}

        //[HttpPut("ApproveStudent/{id}")]
        //public IActionResult ApproveStudent(int id)
        //{
        //    var result = _studentRepository.ApproveStudent(id);
        //    if (result == 0)
        //    {
        //        return NotFound(new { message = $"Student with ID {id} not found." });
        //    }

        //    return Ok(new { message = "Student approved successfully." });
        //}

        //[HttpPut("RejectStudent/{id}")]
        //public IActionResult RejectStudent(int id)
        //{
        //    var result = _studentRepository.RejectStudent(id);
        //    if (result == 0)
        //    {
        //        return NotFound(new { message = $"Student with ID {id} not found." });
        //    }

        //    return Ok(new { message = "Student rejected successfully." });
        //}
    }
}
