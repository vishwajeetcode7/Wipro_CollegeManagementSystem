using Microsoft.AspNetCore.Mvc;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.Controllers
{
    public class CourseController : Controller
    {
        private readonly HttpClient _client;

        public CourseController(IConfiguration configuration)
        {
            var apiAddress = configuration["ApiAddress"];
            _client = new HttpClient
            {
                BaseAddress = new Uri(apiAddress)
            };
        }

        public async Task<IActionResult> List()
        {
            var response = await _client.GetAsync("api/CourseAPI/ListCourses");
            if (response.IsSuccessStatusCode)
            {
                var courses = await response.Content.ReadFromJsonAsync<IEnumerable<CourseDTO>>();
                return View(courses);
            }
            return View(new List<CourseDTO>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var response = await _client.GetAsync($"api/CourseAPI/SingleCourse?Id={id}");
            if (response.IsSuccessStatusCode)
            {
                var course = await response.Content.ReadFromJsonAsync<CourseDTODetails>();
                return View(course);
            }
            return NotFound();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseDTO model)
        {
            if (ModelState.IsValid)
            {
                var response = await _client.PostAsJsonAsync("api/CourseAPI/CreateCourse", model);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(List));
                }
                ModelState.AddModelError(string.Empty, "Unable to create course.");
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var response = await _client.GetAsync($"api/CourseAPI/SingleCourse?id={id}");
            if (response.IsSuccessStatusCode)
            {
                var course = await response.Content.ReadFromJsonAsync<CourseDTO>();
                return View(course);
            }
            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CourseDTO model)
        {
            if (ModelState.IsValid)
            {
                var response = await _client.PutAsJsonAsync("api/CourseAPI/UpdateCourse", model);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(List));
                }
                ModelState.AddModelError(string.Empty, "Unable to update course.");
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"api/CourseAPI/DeleteCourse?id={id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(List));
            }
            return NotFound();
        }
        [HttpGet]
        public async Task<IActionResult> GetSchedulesByCourse(int courseId)
        {
            var response = await _client.GetAsync($"api/ClassScheduleAPI/GetSchedulesByCourse/{courseId}");
            if (response.IsSuccessStatusCode)
            {
                var schedules = await response.Content.ReadFromJsonAsync<IEnumerable<ClassScheduleDTO>>();
                return View(schedules);
            }
            ModelState.AddModelError(string.Empty, "Unable to retrieve schedules for this course.");
            return View(new List<ClassScheduleDTO>());
        }
        [HttpGet]
        public async Task<IActionResult> GetStudentsByCourse(int courseId)
        {
            var response = await _client.GetAsync($"api/StudentAPI/GetStudentsByCourse/{courseId}");
            if (response.IsSuccessStatusCode)
            {
                var students = await response.Content.ReadFromJsonAsync<IEnumerable<StudentDTO>>();
                return View(students);
            }
            ModelState.AddModelError(string.Empty, "Unable to retrieve students for this course.");
            return View(new List<StudentDTO>());
        }
        [HttpGet]
        public async Task<IActionResult> GetFacultiesByCourse(int courseId)
        {
            var response = await _client.GetAsync($"api/FacultyAPI/GetFacultiesByCourse/{courseId}");
            if (response.IsSuccessStatusCode)
            {
                var faculties = await response.Content.ReadFromJsonAsync<IEnumerable<FacultyDTO>>();
                return View(faculties);
            }
            ModelState.AddModelError(string.Empty, "Unable to retrieve faculties for this course.");
            return View(new List<FacultyDTO>());
        }
    }
}
