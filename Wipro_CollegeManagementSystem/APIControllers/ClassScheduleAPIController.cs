using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Repository;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.APIControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassScheduleAPIController : ControllerBase
    {
        private readonly IClassScheduleRepository _scheduleRepository;

        public ClassScheduleAPIController(IClassScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        [HttpGet("SingleSchedule/{id}")]
        public ActionResult GetSingleSchedule(int id)
        {
            var schedule = _scheduleRepository.GetClassSchedule(id);
            if (schedule == null)
            {
                return NotFound($"Schedule with ID {id} not found.");
            }

            var scheduleDTO = new ClassScheduleDTO
            {
                Id = schedule.Id,
                CourseId = schedule.CourseId,
                FacultyId = schedule.FacultyId,
                DayOfWeek = schedule.DayOfWeek,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
                Classroom = schedule.Classroom,
                CourseName = schedule.Course.CourseName,
                FacultyName = schedule.Faculty.FullName
            };

            return Ok(scheduleDTO);
        }

        [HttpGet("ListSchedules")]
        public ActionResult<IEnumerable<ClassScheduleDTO>> ListSchedules()
        {
            var schedules = _scheduleRepository.GetClassSchedules();
            var scheduleDTOs = schedules.Select(s => new ClassScheduleDTO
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
            }).ToList();

            return Ok(scheduleDTOs);
        }

        [HttpPost("CreateSchedule")]
        public IActionResult CreateSchedule([FromBody] ClassScheduleDTOCreate model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var scheduleEntity = new ClassSchedule
            {
                CourseId = model.CourseId,
                FacultyId = model.FacultyId,
                DayOfWeek = model.DayOfWeek,
                StartTime = model.StartTime,
                EndTime = model.EndTime,
                Classroom = model.Classroom
            };

            _scheduleRepository.InsertClassSchedule(scheduleEntity);
            return Ok("Class schedule created successfully.");
        }

        [HttpPut("UpdateSchedule")]
        public IActionResult UpdateSchedule([FromBody] ClassScheduleDTOCreate model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var scheduleEntity = _scheduleRepository.GetClassSchedule(model.Id);
            if (scheduleEntity == null)
            {
                return NotFound($"Schedule with ID {model.Id} not found.");
            }

            scheduleEntity.CourseId = model.CourseId;
            scheduleEntity.FacultyId = model.FacultyId;
            scheduleEntity.DayOfWeek = model.DayOfWeek;
            scheduleEntity.StartTime = model.StartTime;
            scheduleEntity.EndTime = model.EndTime;
            scheduleEntity.Classroom = model.Classroom;

            _scheduleRepository.UpdateClassSchedule(scheduleEntity);
            return Ok("Class schedule updated successfully.");
        }

        [HttpDelete("DeleteSchedule")]
        public IActionResult DeleteSchedule(int id)
        {
            var schedule = _scheduleRepository.GetClassSchedule(id);
            if (schedule == null)
            {
                return NotFound($"Schedule with ID {id} not found.");
            }

            _scheduleRepository.DeleteClassSchedule(id);
            return Ok("Class schedule deleted successfully.");
        }

        [HttpGet("GetSchedulesByFaculty/{facultyId}")]
        public ActionResult<IEnumerable<ClassScheduleDTO>> GetSchedulesByFaculty(int facultyId)
        {
            var schedules = _scheduleRepository.GetClassSchedulesByFaculty(facultyId);
            var scheduleDTOs = schedules.Select(s => new ClassScheduleDTO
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
            }).ToList();

            return Ok(scheduleDTOs);
        }

        [HttpGet("GetSchedulesByCourse/{courseId}")]
        public ActionResult<IEnumerable<ClassScheduleDTO>> GetSchedulesByCourse(int courseId)
        {
            var schedules = _scheduleRepository.GetClassSchedulesByCourse(courseId);
            var scheduleDTOs = schedules.Select(s => new ClassScheduleDTO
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
            }).ToList();

            return Ok(scheduleDTOs);
        }
    }
}
