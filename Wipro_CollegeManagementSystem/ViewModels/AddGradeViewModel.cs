using Microsoft.AspNetCore.Mvc.Rendering;

namespace Wipro_CollegeManagementSystem.ViewModels
{
    public class AddGradeViewModel
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int StudentId { get; set; }
        public string GradeValue { get; set; }
        public List<SelectListItem> Students { get; set; }
    }
}
