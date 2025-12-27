using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _configuration;

        public AdminController(IConfiguration configuration)
        {
            _configuration = configuration;
            string apiAddress = _configuration["ApiAddress"];
            Uri baseAddress = new Uri(apiAddress);
            _client = new HttpClient { BaseAddress = baseAddress };
        }

        public async Task<IActionResult> Index()
        {
            HttpResponseMessage response = await _client.GetAsync("api/AdminAPI/ListAdmins");
            if (response.IsSuccessStatusCode)
            {
                var admins = await response.Content.ReadFromJsonAsync<IEnumerable<Admin>>();
                return View(admins);
            }
            return View(new List<Admin>());
        }

        public async Task<IActionResult> Details(int id)
        {
            HttpResponseMessage response = await _client.GetAsync($"api/AdminAPI/GetAdmin/{id}");
            if (response.IsSuccessStatusCode)
            {
                var admin = await response.Content.ReadFromJsonAsync<Admin>();
                return View(admin);
            }
            return NotFound();
        }

        //public async Task<IActionResult> PendingStudents()
        //{
        //    HttpResponseMessage response = await _client.GetAsync("api/AdminAPI/GetPendingStudents");
        //    if (response.IsSuccessStatusCode)
        //    {
        //        var students = await response.Content.ReadFromJsonAsync<IEnumerable<StudentDTO>>();
        //        return View(students);
        //    }
        //    return View(new List<StudentDTO>()); // Return empty list if failure
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> ApproveStudent(int id)
        //{
        //    HttpResponseMessage response = await _client.PutAsJsonAsync($"api/AdminAPI/ApproveStudent/{id}", new { });
        //    if (response.IsSuccessStatusCode)
        //    {
        //        return RedirectToAction(nameof(PendingStudents));
        //    }
        //    ModelState.AddModelError(string.Empty, "Server error. Please try again later.");
        //    return RedirectToAction(nameof(PendingStudents));
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> RejectStudent(int id)
        //{
        //    HttpResponseMessage response = await _client.DeleteAsync($"api/AdminAPI/RejectStudent/{id}");
        //    if (response.IsSuccessStatusCode)
        //    {
        //        return RedirectToAction(nameof(PendingStudents));
        //    }
        //    ModelState.AddModelError(string.Empty, "Server error. Please try again later.");
        //    return RedirectToAction(nameof(PendingStudents));
        //}

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Admin admin)
        {
            if (ModelState.IsValid)
            {
                var userRole = User.FindFirstValue(ClaimTypes.Role);

                if (userRole == "Admin")
                {
                    HttpResponseMessage response = await _client.PostAsJsonAsync("api/AdminAPI/CreateAdmin", admin);
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("AdminDashboard", "Home");
                    }
                }
                else
                {
                    HttpResponseMessage response = await _client.PostAsJsonAsync("api/AdminAPI/CreateAdmin", admin);
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("AdminLogin", "Login");
                    }
                }
                
                ModelState.AddModelError(string.Empty, "Server error. Please try again later.");
            }
            return View(admin);
        }

        public async Task<IActionResult> Edit(int id)
        {
            HttpResponseMessage response = await _client.GetAsync($"api/AdminAPI/GetAdmin/{id}");
            if (response.IsSuccessStatusCode)
            {
                var admin = await response.Content.ReadFromJsonAsync<Admin>();
                return View(admin);
            }
            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Admin admin)
        {
            if (ModelState.IsValid)
            {
                HttpResponseMessage response = await _client.PutAsJsonAsync("api/AdminAPI/UpdateAdmin", admin);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Server error. Please try again later.");
            }
            return View(admin);
        }

        public async Task<IActionResult> Delete(int id)
        {
            HttpResponseMessage response = await _client.GetAsync($"api/AdminAPI/GetAdmin/{id}");
            if (response.IsSuccessStatusCode)
            {
                var admin = await response.Content.ReadFromJsonAsync<Admin>();
                return View(admin);
            }
            return NotFound();
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            HttpResponseMessage response = await _client.DeleteAsync($"api/AdminAPI/DeleteAdmin/{id}");
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            return BadRequest("Server error. Please try again later.");
        }
    }
}
