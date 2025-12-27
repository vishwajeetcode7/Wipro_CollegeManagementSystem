using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Repository;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.APIControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginAPIController : ControllerBase
    {
        private readonly ILoginRepository _loginRepository;
        public LoginAPIController(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }
        [HttpGet("CheckListOfAdmin")]
        public ActionResult CheckListofAdmins()
        {
            List<AdminLoginDTO> lstAdmin = new List<AdminLoginDTO>();
            _loginRepository.GetAdmins().ToList().ForEach(u =>
            {
                AdminLoginDTO adminLoginDTO = null;
                adminLoginDTO = new AdminLoginDTO()
                {
                    AdminId = u.AdminId,
                    Password = u.Password,
                    Email = u.Email,
                };
                lstAdmin.Add(adminLoginDTO);
            });
            return Ok(lstAdmin);
        }
        [HttpGet("CheckListOfFaculties")]
        public ActionResult CheckListofFaculties()
        {
            List<FacultyLoginDTO> lstFaculty = new List<FacultyLoginDTO>();
            _loginRepository.GetFaculties().ToList().ForEach(u =>
            {
                FacultyLoginDTO facultyLoginDTO = null;
                facultyLoginDTO = new FacultyLoginDTO()
                {
                    FacultyId = u.FacultyId,
                    Password = u.Password,
                    Email = u.Email,
                };
                lstFaculty.Add(facultyLoginDTO);
            });
            return Ok(lstFaculty);
        }
        [HttpGet("CheckListOfStudents")]
        public ActionResult CheckListofStudents()
        {
            List<StudentLoginDTO> lstStudent = new List<StudentLoginDTO>();
            _loginRepository.GetStudents().ToList().ForEach(u =>
            {
                StudentLoginDTO studentLoginDTO = null;
                studentLoginDTO = new StudentLoginDTO()
                {
                    StudentId = u.StudentId,
                    Password = u.Password,
                    Email = u.Email,
                };
                lstStudent.Add(studentLoginDTO);
            });
            return Ok(lstStudent);
        }
    }
}
