using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Repository;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.APIControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyAPIController : ControllerBase
    {
        private readonly IFacultyRepository _facultyRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IClassScheduleRepository _classScheduleRepository;

        public FacultyAPIController(IFacultyRepository facultyRepository, ICourseRepository courseRepository, IClassScheduleRepository classScheduleRepository)
        {
            _facultyRepository = facultyRepository;
            _courseRepository = courseRepository;
            _classScheduleRepository = classScheduleRepository;
        }

        [HttpGet("SingleFaculty/{id}")]
        public ActionResult GetSingleFaculty(int id)
        {
            var facultyEntity = _facultyRepository.GetFaculty(id);
            if (facultyEntity == null)
            {
                return NotFound($"Faculty with ID {id} not found.");
            }
            var classSchedules = _classScheduleRepository.GetClassSchedulesByFaculty(id);

            var facultyDTO = new FacultyDTO
            {
                FacultyId = facultyEntity.FacultyId,
                FirstName = facultyEntity.FirstName,
                LastName = facultyEntity.LastName,
                Email = facultyEntity.Email,
                PhoneNumber = facultyEntity.PhoneNumber,
                Department = facultyEntity.Department,
                CoursesTeachingDetails = facultyEntity.CoursesTeaching.Select(c => new CourseDTO
                {
                    Id = c.Id,
                    CourseName = c.CourseName,
                    CourseCode = c.CourseCode,
                    Description = c.Description,
                    Credits = c.Credits,
                    Department = c.Department
                }).ToList(),
            };

            return Ok(facultyDTO);
        }

        [HttpGet("ListFaculties")]
        public ActionResult<IEnumerable<FacultyDTO>> ListFaculties()
        {
            var faculties = _facultyRepository.GetFaculties();
            var facultyDTOs = faculties.Select(f => new FacultyDTO
            {
                FacultyId = f.FacultyId,
                FirstName = f.FirstName,
                LastName = f.LastName,
                Email = f.Email,
                PhoneNumber = f.PhoneNumber,
                Department = f.Department,
                CoursesTeachingDetails = f.CoursesTeaching.Select(c => new CourseDTO
                {
                    Id = c.Id,
                    CourseName = c.CourseName,
                    CourseCode = c.CourseCode,
                    Description = c.Description,
                    Credits = c.Credits,
                    Department = c.Department
                }).ToList()
            });

            return Ok(facultyDTOs);
        }

        [HttpPost("CreateFaculty")]
        public IActionResult CreateFaculty([FromBody] FacultyDTOCreate model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var facultyEntity = new Faculty
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Password = model.Password,
                PhoneNumber = model.PhoneNumber,
                Department = model.Department,
                CoursesTeaching = new List<Course>()
            };

            if (model.SelectedCourseIds != null && model.SelectedCourseIds.Any())
            {
                foreach (var courseId in model.SelectedCourseIds)
                {
                    var course = _courseRepository.GetCourse(courseId);
                    if (course != null)
                    {
                        facultyEntity.CoursesTeaching.Add(course);
                    }
                    else
                    {
                        return BadRequest(new { message = $"Course with ID {courseId} not found." });
                    }
                }
            }

            _facultyRepository.InsertFaculty(facultyEntity);
            return Ok(new { message = "Faculty created successfully." });
        }

        [HttpPut("UpdateFaculty")]
        public IActionResult UpdateFaculty([FromBody] FacultyDTOUpdate facultyDTOupdate)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var faculty = _facultyRepository.GetFaculty(facultyDTOupdate.FacultyId);
            if (faculty == null)
            {
                return NotFound(new { message = $"Faculty with ID {facultyDTOupdate.FacultyId} not found." });
            }

            faculty.FirstName = facultyDTOupdate.FirstName;
            faculty.LastName = facultyDTOupdate.LastName;
            faculty.Email = facultyDTOupdate.Email;
            faculty.Password = facultyDTOupdate.Password;
            faculty.PhoneNumber = facultyDTOupdate.PhoneNumber;
            faculty.Department = facultyDTOupdate.Department;

            // Update courses
            var existingCourses = faculty.CoursesTeaching.ToList();
            var updatedCourseIds = facultyDTOupdate.CoursesTeaching;

            // Remove courses not in the updated list
            var coursesToRemove = existingCourses.Where(c => !updatedCourseIds.Contains(c.Id)).ToList();
            foreach (var course in coursesToRemove)
            {
                faculty.CoursesTeaching.Remove(course);
            }

            // Add new courses
            var coursesToAdd = _courseRepository.GetCoursesByIds(updatedCourseIds);
            foreach (var course in coursesToAdd)
            {
                if (!faculty.CoursesTeaching.Contains(course))
                {
                    faculty.CoursesTeaching.Add(course);
                }
            }

            _facultyRepository.UpdateFaculty(faculty);

            return Ok(new { message = "Faculty updated successfully." });
        }

        [HttpDelete("DeleteFaculty")]
        public IActionResult DeleteFaculty(int id)
        {
            var faculty = _facultyRepository.GetFaculty(id);
            if (faculty == null)
            {
                return NotFound($"Faculty with ID {id} not found.");
            }

            _facultyRepository.DeleteFaculty(id);
            return Ok("Faculty deleted successfully.");
        }
        [HttpGet("GetFacultiesByCourse/{courseId}")]
        public ActionResult<IEnumerable<FacultyDTO>> GetFacultiesByCourse(int courseId)
        {
            var faculties = _facultyRepository.GetFacultiesByCourse(courseId);
            if (faculties == null || !faculties.Any())
            {
                return NotFound(new { message = "No faculties found for this course" });
            }

            var facultyDTOs = faculties.Select(f => new FacultyDTO
            {
                FacultyId = f.FacultyId,
                FirstName = f.FirstName,
                LastName = f.LastName,
                Email = f.Email,
                PhoneNumber = f.PhoneNumber,
                Department = f.Department
            });

            return Ok(facultyDTOs);
        }
    }
}
