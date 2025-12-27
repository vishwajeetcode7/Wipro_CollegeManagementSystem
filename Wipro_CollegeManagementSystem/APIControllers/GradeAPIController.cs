using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Repository;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.APIControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradeAPIController : ControllerBase
    {
        private readonly IGradeRepository _gradeRepository;

        public GradeAPIController(IGradeRepository gradeRepository)
        {
            _gradeRepository = gradeRepository;
        }

        [HttpGet("{courseId}")]
        public IActionResult GetGradesByCourse(int courseId)
        {
            var grades = _gradeRepository.GetGradesByCourse(courseId);
            return Ok(grades);
        }

        [HttpGet("{courseId}/{studentId}")]
        public IActionResult GetGrade(int courseId, int studentId)
        {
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
                CourseName = grade.Course?.CourseName,
                GradeValue = grade.GradeValue
            };
            return Ok(gradeDto);
        }

        [HttpPost]
        public IActionResult AddGrade([FromBody] Grade grade)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _gradeRepository.AddGrade(grade);
            return CreatedAtAction(nameof(GetGrade), new { courseId = grade.CourseId, studentId = grade.StudentId }, grade);
        }

        [HttpPut]
        public IActionResult UpdateGrade([FromBody] Grade grade)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _gradeRepository.UpdateGrade(grade);
            return NoContent();
        }
    }
}
