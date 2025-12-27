using Microsoft.AspNetCore.Mvc;

namespace Wipro_CollegeManagementSystem.ViewModels
{
    public class AdminLoginViewModel
    {
        [HiddenInput]
        public Int32 AdminId { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}
