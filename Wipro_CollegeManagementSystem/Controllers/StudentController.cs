using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Services.Repository;
using System.Security.Claims;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _configuration;
        private readonly ICourseRepository _courseRepository;
        private readonly IGradeRepository _gradeRepository;

        public StudentController(IConfiguration configuration, ICourseRepository courseRepository, IGradeRepository gradeRepository)
        {
            _configuration = configuration;
            string apiAddress = _configuration["ApiAddress"];
            Uri baseAddress = new Uri(apiAddress);
            _client = new HttpClient { BaseAddress = baseAddress };
            _courseRepository = courseRepository;
            _gradeRepository = gradeRepository;
        }

        public async Task<IActionResult> ListStudents()
        {
            HttpResponseMessage response = await _client.GetAsync("api/StudentAPI/ListStudents");
            if (response.IsSuccessStatusCode)
            {
                var students = await response.Content.ReadFromJsonAsync<IEnumerable<StudentDTO>>();
                return View(students);
            }
            return View(new List<StudentDTO>()); // return empty list if failure
        }

        public async Task<IActionResult> Details(int id)
        {
            HttpResponseMessage response = await _client.GetAsync($"api/StudentAPI/GetStudent/{id}");
            if (response.IsSuccessStatusCode)
            {
                var student = await response.Content.ReadFromJsonAsync<StudentDTO>();
                return View(student);
            }
            return NotFound();
        }
        public IActionResult Create()
        {
            var courses = _courseRepository.GetCourses();
            ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentDTOCreate model)
        {
            if (ModelState.IsValid)
            {
                var response = await _client.PostAsJsonAsync("api/StudentAPI/CreateStudent", model);
                if (response.IsSuccessStatusCode)
                {
                    var userRole = User.FindFirstValue(ClaimTypes.Role);

                    if (userRole == "Admin")
                    {
                        return RedirectToAction("ListStudents", "Student");
                    }
                    else
                    {
                        return RedirectToAction("StudentLogin", "Login");
                    }
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, $"Unable to create student: {errorMessage}");
            }
            var courses = _courseRepository.GetCourses();
            ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            // Fetch student details
            var studentResponse = await _client.GetAsync($"api/StudentAPI/GetStudent/{id}");
            if (studentResponse.IsSuccessStatusCode)
            {
                var student = await studentResponse.Content.ReadFromJsonAsync<StudentDTOUpdate>();

                // Fetch available courses for the dropdown
                var coursesResponse = await _client.GetAsync("api/CourseAPI/ListCourses");
                if (coursesResponse.IsSuccessStatusCode)
                {
                    var courses = await coursesResponse.Content.ReadFromJsonAsync<IEnumerable<CourseDTO>>();
                    ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName");

                    student.Courses = student.Courses ?? new List<int>(); // Ensure Courses is not null
                }

                return View(student);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StudentDTOUpdate model)
        {
            if (ModelState.IsValid)
            {
                // Send updated student details to API
                var response = await _client.PutAsJsonAsync("api/StudentAPI/UpdateStudent", model);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("ListStudents"); // Redirect to the list or details view
                }

                ModelState.AddModelError(string.Empty, "Server error. Please try again later.");
            }

            // Fetch the available courses again if validation fails
            var coursesResponse = await _client.GetAsync("api/CourseAPI/ListCourses");
            if (coursesResponse.IsSuccessStatusCode)
            {
                var courses = await coursesResponse.Content.ReadFromJsonAsync<IEnumerable<CourseDTO>>();
                ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName");
            }

            return View(model);
        }

    public async Task<IActionResult> Delete(int id)
        {
            HttpResponseMessage response = await _client.GetAsync($"api/StudentAPI/GetStudent/{id}");
            if (response.IsSuccessStatusCode)
            {
                var student = await response.Content.ReadFromJsonAsync<StudentDTO>();
                return View(student);
            }
            return NotFound();
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            HttpResponseMessage response = await _client.DeleteAsync($"api/StudentAPI/DeleteStudent/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("ListStudents");
            }
            return BadRequest("Server error. Please try again later.");
        }

        [HttpGet("Student/ViewClassSchedules/{courseId}")]
        public async Task<IActionResult> ViewClassSchedules(int courseId)
        {
            var response = await _client.GetAsync($"api/ClassScheduleAPI/GetSchedulesByCourse/{courseId}");

            if (response.IsSuccessStatusCode)
            {
                var schedules = await response.Content.ReadFromJsonAsync<IEnumerable<ClassScheduleDTO>>();
                return View(schedules);
            }
            TempData["errorApi"] = "Error retrieving class schedules.";
            return RedirectToAction("StudentDashboard");
        }

        [HttpGet("Student/ViewGrades/{courseId}")]
        public IActionResult ViewGrades(int courseId)
        {
            var studentIdClaim = User.Claims.FirstOrDefault(c => c.Type == "StudentId")?.Value;
            if (studentIdClaim == null || !int.TryParse(studentIdClaim, out int studentId))
            {
                return RedirectToAction("StudentLogin", "Login");
            }

            var grade = _gradeRepository.GetGrade(studentId, courseId);
            if (grade == null)
            {
                return NotFound();
            }

            var gradeDto = new GradeDTO
            {
                GradeId = grade.Id,
                StudentId = grade.StudentId,
                CourseId = grade.CourseId,
                CourseName = grade.Course?.CourseName ?? "Unknown",
                GradeValue = grade.GradeValue
            };

            return View(gradeDto);
        }
        
    }
}
