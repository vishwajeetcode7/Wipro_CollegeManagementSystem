using Microsoft.AspNetCore.Mvc;

namespace Wipro_CollegeManagementSystem.ViewModels
{
    public class StudentLoginViewModel
    {
        [HiddenInput]
        public Int32 StudentId { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}
