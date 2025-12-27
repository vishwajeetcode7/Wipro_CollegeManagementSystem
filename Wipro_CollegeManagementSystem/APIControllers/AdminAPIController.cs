using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Repository;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.APIControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminAPIController : ControllerBase
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IStudentRepository _studentRepository;

        public AdminAPIController(IAdminRepository adminRepository, IStudentRepository studentRepository)
        {
            _adminRepository = adminRepository;
            _studentRepository = studentRepository;
        }

        [HttpGet("ListAdmins")]
        public ActionResult<IEnumerable<Admin>> ListAdmins()
        {
            var admins = _adminRepository.GetAdmins();
            return Ok(admins);
        }

        [HttpGet("GetAdmin/{id}")]
        public ActionResult<Admin> GetAdmin(int id)
        {
            var admin = _adminRepository.GetAdmin(id);
            if (admin == null)
            {
                return NotFound(new { message = $"Admin with ID {id} not found." });
            }
            return Ok(admin);
        }

        [HttpPost("CreateAdmin")]
        public IActionResult CreateAdmin([FromBody] Admin admin)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _adminRepository.InsertAdmin(admin);
            return Ok(new { message = "Admin created successfully." });
        }

        [HttpPut("UpdateAdmin")]
        public IActionResult UpdateAdmin([FromBody] Admin admin)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existingAdmin = _adminRepository.GetAdmin(admin.AdminId);
            if (existingAdmin == null)
            {
                return NotFound(new { message = $"Admin with ID {admin.AdminId} not found." });
            }
            _adminRepository.UpdateAdmin(admin);
            return Ok(new { message = "Admin updated successfully." });
        }

        [HttpDelete("DeleteAdmin/{id}")]
        public IActionResult DeleteAdmin(int id)
        {
            var admin = _adminRepository.GetAdmin(id);
            if (admin == null)
            {
                return NotFound(new { message = $"Admin with ID {id} not found." });
            }
            _adminRepository.DeleteAdmin(id);
            return Ok(new { message = "Admin deleted successfully." });
        }

        //[HttpGet("GetPendingStudents")]
        //public ActionResult<IEnumerable<StudentDTO>> GetPendingStudents()
        //{
        //    var students = _studentRepository.GetPendingStudents();
        //    if (students == null || !students.Any())
        //    {
        //        return NotFound(new { message = "No pending students found." });
        //    }

        //    var studentDTOs = students.Select(s => new StudentDTO
        //    {
        //        StudentId= s.StudentId,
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
        //        return NotFound(new { message = $"Student with ID {id} not found or already approved." });
        //    }
        //    return Ok(new { message = "Student approved successfully." });
        //}

        //[HttpDelete("RejectStudent/{id}")]
        //public IActionResult RejectStudent(int id)
        //{
        //    var result = _studentRepository.RejectStudent(id);
        //    if (result == 0)
        //    {
        //        return NotFound(new { message = $"Student with ID {id} not found." });
        //    }
        //    return Ok(new { message = "Student rejected and removed successfully." });
        //}
    }
}
