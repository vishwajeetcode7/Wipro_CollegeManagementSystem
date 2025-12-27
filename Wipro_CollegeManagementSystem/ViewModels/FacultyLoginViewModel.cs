using Microsoft.AspNetCore.Mvc;

namespace Wipro_CollegeManagementSystem.ViewModels
{
    public class FacultyLoginViewModel
    {
        [HiddenInput]
        public Int32 FacultyId { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}
