using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services.Repository;
using System.Diagnostics;
using System.Security.Claims;
using Wipro_CollegeManagementSystem.DTO;
using Wipro_CollegeManagementSystem.Models;
using Wipro_CollegeManagementSystem.ViewModels;

namespace Wipro_CollegeManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _client;
        private readonly IGradeRepository _gradeRepository;

        public HomeController(IHttpClientFactory clientFactory, IGradeRepository gradeRepository)
        {
            _client = clientFactory.CreateClient("FacultyApiClient");
            _gradeRepository = gradeRepository;
        }
        public IActionResult Index()
        {
            return View();
        }
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            var adminIdClaim = User.Claims.FirstOrDefault(c => c.Type == "AdminId")?.Value;

            if (adminIdClaim == null)
            {
                return RedirectToAction("AdminLogin", "Login");
            }

            if (!int.TryParse(adminIdClaim, out int adminId))
            {
                return RedirectToAction("AdminLogin", "Login");
            }

            var response = await _client.GetAsync($"api/AdminAPI/GetAdmin/{adminId}");

            if (response.IsSuccessStatusCode)
            {
                var admin = await response.Content.ReadFromJsonAsync<Admin>();

                if (admin != null)
                {
                    return View(admin);
                }
            }
            TempData["errorApi"] = "Error retrieving admin details.";
            return RedirectToAction("AdminLogin", "Login");
        }
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> StudentDashboard()
        {
            var studentIdClaim = User.Claims.FirstOrDefault(c => c.Type == "StudentId")?.Value;

            if (studentIdClaim == null)
            {
                return RedirectToAction("StudentLogin", "Login");
            }

            if (!int.TryParse(studentIdClaim, out int studentId))
            {
                return RedirectToAction("StudentLogin", "Login");
            }

            var studentResponse = await _client.GetAsync($"api/StudentAPI/Getstudent/{studentId}");

            if (!studentResponse.IsSuccessStatusCode)
            {
                TempData["errorApi"] = "Error retrieving student details.";
                return RedirectToAction("StudentLogin", "Login");
            }

            var student = await studentResponse.Content.ReadFromJsonAsync<StudentDTO>();

            if (student == null)
            {
                ModelState.AddModelError(string.Empty, "Student not found.");
                return View(new StudentDashboardViewModel { Student = student });
            }

            if (student.CourseDetails == null || !student.CourseDetails.Any())
            {
                ModelState.AddModelError(string.Empty, "No enrolled courses found for this student.");
                return View(new StudentDashboardViewModel { Student = student });
            }

            var schedules = new List<ClassScheduleDTO>();
            var grades = new List<GradeDTO>();

            foreach (var course in student.CourseDetails)
            {
                var scheduleResponse = await _client.GetAsync($"api/ClassScheduleAPI/GetSchedulesByCourse/{course.Id}");

                if (scheduleResponse.IsSuccessStatusCode)
                {
                    var courseSchedules = await scheduleResponse.Content.ReadFromJsonAsync<IEnumerable<ClassScheduleDTO>>();
                    if (courseSchedules != null)
                    {
                        schedules.AddRange(courseSchedules);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, $"No schedules found for course {course.Id}.");
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, $"Error retrieving schedules for course {course.Id}.");
                }

                var gradeResponse = _gradeRepository.GetGrade(student.StudentId, course.Id);

                if (gradeResponse != null)
                {
                    var gradeDto = new GradeDTO
                    {
                        GradeId = gradeResponse.Id,
                        StudentId = gradeResponse.StudentId,
                        CourseId = gradeResponse.CourseId,
                        CourseName = gradeResponse.Course?.CourseName ?? "Unknown",
                        GradeValue = gradeResponse.GradeValue
                    };

                    grades.Add(gradeDto);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, $"No grade found for course {course.Id}.");
                }
            }
            var dashboardViewModel = new StudentDashboardViewModel
            {
                Student = student,
                ClassSchedules = schedules,
                Grades = grades
            };

            return View(dashboardViewModel);
        }

        [Authorize(Roles = "Faculty")]
        public async Task<IActionResult> FacultyDashboard()
        {
            var facultyIdClaim = User.Claims.FirstOrDefault(c => c.Type == "FacultyId")?.Value;
            if (facultyIdClaim == null)
            {
                return RedirectToAction("FacultyLogin", "Login");
            }

            int facultyId;
            if (!int.TryParse(facultyIdClaim, out facultyId))
            {
                return RedirectToAction("FacultyLogin", "Login");
            }
            var response = await _client.GetAsync($"api/FacultyAPI/SingleFaculty/{facultyId}");
            if (response.IsSuccessStatusCode)
            {
                var faculty = await response.Content.ReadFromJsonAsync<FacultyDTO>();
                if (faculty != null)
                {
                    return View(faculty);
                }
            }
            TempData["errorApi"] = "Error retrieving faculty details.";
            return RedirectToAction("FacultyLogin", "Login");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
