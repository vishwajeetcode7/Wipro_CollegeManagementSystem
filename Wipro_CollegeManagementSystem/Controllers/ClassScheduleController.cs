using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Repository;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.Controllers
{
    [Authorize(Roles ="Admin")]
    public class ClassScheduleController : Controller
    {
        private readonly HttpClient _client;
        private readonly ICourseRepository _courseRepository;
        private readonly IFacultyRepository _facultyRepository;
        public ClassScheduleController(IConfiguration configuration, ICourseRepository courseRepository, IFacultyRepository facultyRepository)
        {
            var apiAddress = configuration["ApiAddress"];
            _client = new HttpClient
            {
                BaseAddress = new Uri(apiAddress)
            };
            _courseRepository = courseRepository;
            _facultyRepository = facultyRepository;
        }
        public async Task<IActionResult> List()
        {
            var response = await _client.GetAsync("api/ClassScheduleAPI/ListSchedules");
            if (response.IsSuccessStatusCode)
            {
                var schedules = await response.Content.ReadFromJsonAsync<IEnumerable<ClassScheduleDTO>>();
                return View(schedules);
            }
            return View(new List<ClassScheduleDTO>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var response = await _client.GetAsync($"api/ClassScheduleAPI/SingleSchedule/{id}");
            if (response.IsSuccessStatusCode)
            {
                var schedule = await response.Content.ReadFromJsonAsync<ClassScheduleDTO>();
                return View(schedule);
            }
            return NotFound();
        }
        public IActionResult Create()
        {
            var courses = _courseRepository.GetCourses();
            var faculties = _facultyRepository.GetFaculties();

            ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName");
            ViewBag.FacultySelectList = new SelectList(faculties, "FacultyId", "FullName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClassScheduleDTOCreate model)
        {
            if (ModelState.IsValid)
            {
                var response = await _client.PostAsJsonAsync("api/ClassScheduleAPI/CreateSchedule", model);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("List");
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, $"Unable to create class schedule: {errorMessage}");
            }

            var courses = _courseRepository.GetCourses();
            var faculties = _facultyRepository.GetFaculties();
            ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName");
            ViewBag.FacultySelectList = new SelectList(faculties, "FacultyId", "FullName");

            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var schedule = await _client.GetFromJsonAsync<ClassScheduleDTOCreate>($"api/ClassScheduleAPI/SingleSchedule/{id}");
            if (schedule == null)
            {
                return NotFound();
            }

            var courses = _courseRepository.GetCourses();
            var faculties = _facultyRepository.GetFaculties();

            ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName", schedule.CourseId);
            ViewBag.FacultySelectList = new SelectList(faculties, "FacultyId", "FullName", schedule.FacultyId);

            return View(schedule);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ClassScheduleDTOCreate model)
        {
            if (ModelState.IsValid)
            {
                var response = await _client.PutAsJsonAsync($"api/ClassScheduleAPI/UpdateSchedule", model);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(List));
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, $"Unable to update class schedule: {errorMessage}");
            }

            var courses = _courseRepository.GetCourses();
            var faculties = _facultyRepository.GetFaculties();
            ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName", model.CourseId);
            ViewBag.FacultySelectList = new SelectList(faculties, "FacultyId", "FullName", model.FacultyId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"api/ClassScheduleAPI/DeleteSchedule?id={id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(List));
            }
            return NotFound();
        }
    }
}
