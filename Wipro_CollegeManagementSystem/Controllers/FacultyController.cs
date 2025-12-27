using Azure;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Repository;
using Wipro_CollegeManagementSystem.DTO;
using Wipro_CollegeManagementSystem.ViewModels;

namespace Wipro_CollegeManagementSystem.Controllers
{
    public class FacultyController : Controller
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _configuration;
        private readonly ICourseRepository _courseRepository;
        private readonly IClassScheduleRepository _classScheduleRepository;
        private readonly IFacultyRepository _facultyRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IStudentRepository _studentRepository;

        public FacultyController(IConfiguration configuration, ICourseRepository courseRepository, IClassScheduleRepository classScheduleRepository, IFacultyRepository facultyRepository, IGradeRepository gradeRepository, IStudentRepository studentRepository)
        {
            _configuration = configuration;
            string apiAddress = _configuration["ApiAddress"];
            Uri baseAddress = new Uri(apiAddress);
            _client = new HttpClient { BaseAddress = baseAddress };
            _courseRepository = courseRepository;
            _classScheduleRepository = classScheduleRepository;
            _facultyRepository = facultyRepository;
            _gradeRepository = gradeRepository;
            _studentRepository = studentRepository;
        }

        public async Task<IActionResult> List()
        {
            var response = await _client.GetAsync("api/FacultyAPI/ListFaculties");
            if (response.IsSuccessStatusCode)
            {
                var faculties = await response.Content.ReadFromJsonAsync<IEnumerable<FacultyDTO>>();
                return View(faculties);
            }
            return View(new List<FacultyDTO>());
        }

        public async Task<IActionResult> Details(int id)
        {
            var response = await _client.GetAsync($"api/FacultyAPI/SingleFaculty/{id}");
            if (response.IsSuccessStatusCode)
            {
                var faculty = await response.Content.ReadFromJsonAsync<FacultyDTO>();
                return View(faculty);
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
        public async Task<IActionResult> Create(FacultyDTOCreate model)
        {
            if (ModelState.IsValid)
            {
                var response = await _client.PostAsJsonAsync("api/FacultyAPI/CreateFaculty", model);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("FacultyLogin", "Login");
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, $"Unable to create faculty: {errorMessage}");
            }
            var courses = _courseRepository.GetCourses();
            ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var facultyResponse = await _client.GetAsync($"api/FacultyAPI/SingleFaculty/{id}");
            if (facultyResponse.IsSuccessStatusCode)
            {
                var faculty = await facultyResponse.Content.ReadFromJsonAsync<FacultyDTOUpdate>();
                var coursesResponse = await _client.GetAsync("api/CourseAPI/ListCourses");
                if (coursesResponse.IsSuccessStatusCode)
                {
                    var courses = await coursesResponse.Content.ReadFromJsonAsync<IEnumerable<CourseDTO>>();
                    ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName");

                    faculty.CoursesTeaching = faculty.CoursesTeaching ?? new List<int>();
                }

                return View(faculty);
            }

            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(FacultyDTOUpdate model)
        {
            if (ModelState.IsValid)
            {
                var response = await _client.PutAsJsonAsync("api/FacultyAPI/UpdateFaculty", model);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("List");
                }

                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, $"Unable to update faculty: {errorMessage}");
            }

            var coursesResponse = await _client.GetAsync("api/CourseAPI/ListCourses");
            if (coursesResponse.IsSuccessStatusCode)
            {
                var courses = await coursesResponse.Content.ReadFromJsonAsync<IEnumerable<CourseDTO>>();
                ViewBag.CourseSelectList = new SelectList(courses, "Id", "CourseName");
            }

            return View(model);
        }

        public async Task<IActionResult> ListFaculty()
        {
            var facultyResponse = await _client.GetAsync("api/FacultyAPI/ListFaculties");
            if (facultyResponse.IsSuccessStatusCode)
            {
                var faculties = await facultyResponse.Content.ReadFromJsonAsync<IEnumerable<FacultyDTO>>();
                return View(faculties);
            }

            return View(new List<FacultyDTO>());
        }

        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"api/FacultyAPI/DeleteFaculty?id={id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("List");
            }
            return NotFound();
        }
        [HttpGet]
        public async Task<IActionResult> GetSchedulesByFaculty(int facultyId)
        {
            var response = await _client.GetAsync($"api/ClassScheduleAPI/GetSchedulesByFaculty/{facultyId}");
            if (response.IsSuccessStatusCode)
            {
                var schedules = await response.Content.ReadFromJsonAsync<IEnumerable<ClassScheduleDTO>>();
                return View(schedules);
            }
            ModelState.AddModelError(string.Empty, "Unable to retrieve schedules for this faculty.");
            return View(new List<ClassScheduleDTO>());
        }
        [HttpGet]
        public async Task<IActionResult> ManageGrades(int courseId)
        {
            var grades = _gradeRepository.GetGradesByCourse(courseId);

            var response = await _client.GetAsync($"api/StudentAPI/GetStudentsByCourse/{courseId}");
            if (response.IsSuccessStatusCode)
            {
                var students = await response.Content.ReadFromJsonAsync<IEnumerable<StudentDTO>>();
                foreach (var student in students)
                {
                    var existingGrade = grades.FirstOrDefault(g => g.StudentId == student.StudentId);
                    if (existingGrade == null)
                    {
                        var newGrade = new Grade
                        {
                            StudentId = student.StudentId,
                            CourseId = courseId,
                            GradeValue = ""
                        };
                        _gradeRepository.AddGrade(newGrade);
                    }
                }
            }

            grades = _gradeRepository.GetGradesByCourse(courseId);

            var viewModel = new ManageGradesViewModel
            {
                CourseId = courseId,
                CourseName = _courseRepository.GetCourseName(courseId),
                Grades = grades.Select(g => new StudentGradeViewModel
                {
                    StudentId = g.StudentId,
                    StudentName = g.Student.FullName,
                    GradeValue = g.GradeValue
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateGrades(int courseId, List<StudentGradeViewModel> gradeUpdates)
        {
            var existingGrades = _gradeRepository.GetGradesByCourse(courseId);
            var existingGradesDict = existingGrades.ToDictionary(g => g.StudentId);

            foreach (var gradeUpdate in gradeUpdates)
            {
                if (existingGradesDict.TryGetValue(gradeUpdate.StudentId, out var existingGrade))
                {
                    existingGrade.GradeValue = gradeUpdate.GradeValue;
                    _gradeRepository.UpdateGrade(existingGrade);
                }
                else
                {
                    var newGrade = new Grade
                    {
                        StudentId = gradeUpdate.StudentId,
                        CourseId = courseId,
                        GradeValue = gradeUpdate.GradeValue
                    };
                    _gradeRepository.AddGrade(newGrade);
                }
            }
            return RedirectToAction("ManageGrades", new { courseId });
        }

    }
}
