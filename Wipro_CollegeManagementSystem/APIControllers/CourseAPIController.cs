using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Repository;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.APIControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseAPIController : ControllerBase
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IClassScheduleRepository _classScheduleRepository;

        public CourseAPIController(ICourseRepository courseRepository, IClassScheduleRepository classScheduleRepository)
        {
            _courseRepository = courseRepository;
            _classScheduleRepository = classScheduleRepository;
        }

        [HttpGet("SingleCourse")]
        public ActionResult GetSingleCourse(int id)
        {
            var courseEntity = _courseRepository.GetCourse(id);
            if (courseEntity == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }
            var classSchedules = _classScheduleRepository.GetClassSchedulesByCourse(id);
            CourseDTODetails courseDTODetails = new CourseDTODetails
            {
                Id = courseEntity.Id,
                CourseName = courseEntity.CourseName,
                CourseCode = courseEntity.CourseCode,
                Description = courseEntity.Description,
                Credits = courseEntity.Credits,
                Department = courseEntity.Department,
                ClassSchedules = classSchedules.Select(s => new ClassScheduleDTO
                {
                    Id = s.Id,
                    CourseId = s.CourseId,
                    FacultyId = s.FacultyId,
                    DayOfWeek = s.DayOfWeek,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    Classroom = s.Classroom,
                    CourseName = s.Course.CourseName,
                    FacultyName = s.Faculty.FullName
                }).ToList()
            };

            return Ok(courseDTODetails);
        }

        [HttpGet("ListCourses")]
        public ActionResult ListCourses()
        {
            var courses = _courseRepository.GetCourses();
            List<CourseDTO> courseDTOs = courses.Select(c => new CourseDTO
            {
                Id = c.Id,
                CourseName = c.CourseName,
                CourseCode = c.CourseCode,
                Description = c.Description,
                Credits = c.Credits,
                Department = c.Department
            }).ToList();

            return Ok(courseDTOs);
        }

        [HttpPost("CreateCourse")]
        public IActionResult CreateCourse([FromBody] CourseDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Course courseEntity = new Course
            {
                CourseName = model.CourseName,
                CourseCode = model.CourseCode,
                Description = model.Description,
                Credits = model.Credits,
                Department = model.Department
            };

            _courseRepository.InsertCourse(courseEntity);
            return Ok("Course created successfully.");
        }

        [HttpPut("UpdateCourse")]
        public IActionResult UpdateCourse([FromBody] CourseDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var courseEntity = _courseRepository.GetCourse(model.Id);
            if (courseEntity == null)
            {
                return NotFound($"Course with ID {model.Id} not found.");
            }

            courseEntity.CourseName = model.CourseName;
            courseEntity.CourseCode = model.CourseCode;
            courseEntity.Description = model.Description;
            courseEntity.Credits = model.Credits;
            courseEntity.Department = model.Department;

            _courseRepository.UpdateCourse(courseEntity);
            return Ok("Course updated successfully.");
        }

        [HttpDelete("DeleteCourse")]
        public IActionResult DeleteCourse(int id)
        {
            var course = _courseRepository.GetCourse(id);
            if (course == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }

            _courseRepository.DeleteCourse(id);
            return Ok("Course deleted successfully.");
        }

        [HttpGet("GetCoursesByDepartment/{department}")]
        public ActionResult<IEnumerable<CourseDTO>> GetCoursesByDepartment(string department)
        {
            var courses = _courseRepository.GetCoursesByDepartment(department);
            if (courses == null || !courses.Any())
            {
                return NotFound(new { message = "No courses found for this department" });
            }
            return Ok(courses);
        }
    }
}
