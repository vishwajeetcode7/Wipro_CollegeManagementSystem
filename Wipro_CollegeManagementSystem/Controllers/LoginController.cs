using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Wipro_CollegeManagementSystem.ViewModels;
using Newtonsoft.Json;

namespace Wipro_CollegeManagementSystem.Controllers
{
    public class LoginController : Controller
    {
        HttpClient _client;
        IConfiguration configuration;
        public LoginController(IConfiguration _configuration)
        {
            configuration = _configuration;
            string apiAddress = configuration["ApiAddress"];
            Uri baseAddress = new Uri(apiAddress);
            _client = new HttpClient();
            _client.BaseAddress = baseAddress;
        }
        public IActionResult AdminLogin()
        {
            return View();
        }
        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> AdminLogin(AdminLoginViewModel modelLogin)
        {
            if (ModelState.IsValid)
            {
                List<AdminLoginViewModel> lstAdmins = new List<AdminLoginViewModel>();
                HttpResponseMessage res = await _client.GetAsync("api/LoginAPI/CheckListofAdmin");
                if (res.IsSuccessStatusCode)
                {
                    var result = res.Content.ReadAsStringAsync().Result;
                    lstAdmins = JsonConvert.DeserializeObject<List<AdminLoginViewModel>>(result);
                    var Data = lstAdmins.FirstOrDefault(u => u.Email == modelLogin.Email);
                    if (Data != null)
                    {
                        bool isValid = (Data.Email == modelLogin.Email && Data.Password == modelLogin.Password);
                        if (isValid)
                        {
                            var userClaims = new List<Claim>
                            {
                                new Claim(ClaimTypes.Email,Data.Email),
                                new Claim(ClaimTypes.Role ,"Admin"),
                                new Claim("AdminId", Convert.ToString(Data.AdminId))
                            };
                            var userIdentity = new ClaimsIdentity(userClaims,"Admin");
                            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(userIdentity));

                            return RedirectToAction("AdminDashboard", "Home");
                        }
                        else
                        {
                            TempData["errorPassword"] = "Invalid Password";
                            return View(modelLogin);
                        }
                    }
                    else
                    {
                        TempData["errorUserName"] = "Admin not found!";
                        return View(modelLogin);
                    }
                }
                else
                {
                    TempData["errorApi"] = "Cant connect to Api";
                    return View(modelLogin);
                }
            }
            return View(modelLogin);
        }
        public async Task<IActionResult> AdminLogout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            Response.Cookies.Delete("AspNetCore.Cookies");
            return RedirectToAction("Index", "Home");
        }
        public IActionResult StudentLogin()
        {
            return View();
        }
        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> StudentLogin(StudentLoginViewModel modelLogin)
        {
            if (ModelState.IsValid)
            {
                List<StudentLoginViewModel> lstStudents = new List<StudentLoginViewModel>();
                HttpResponseMessage res = await _client.GetAsync("api/LoginAPI/CheckListofStudents");
                if (res.IsSuccessStatusCode)
                {
                    var result = res.Content.ReadAsStringAsync().Result;
                    lstStudents = JsonConvert.DeserializeObject<List<StudentLoginViewModel>>(result);
                    var Data = lstStudents.FirstOrDefault(u => u.Email == modelLogin.Email);
                    if (Data != null)
                    {
                        bool isValid = (Data.Email == modelLogin.Email && Data.Password == modelLogin.Password);
                        if (isValid)
                        {
                            var userClaims = new List<Claim>
                            {
                                new Claim(ClaimTypes.Email,Data.Email),
                                new Claim(ClaimTypes.Role,"Student"),
                                new Claim("StudentId", Convert.ToString(Data.StudentId))

                            };
                            var userIdentity = new ClaimsIdentity(userClaims, "Student");
                            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(userIdentity));
                            return RedirectToAction("StudentDashboard", "Home");
                        }
                        else
                        {
                            TempData["errorPassword"] = "Invalid Password";
                            return View(modelLogin);
                        }
                    }
                    else
                    {
                        TempData["errorUserName"] = "Student not found!";
                        return View(modelLogin);
                    }
                }
                else
                {
                    TempData["errorApi"] = "Cant connect to Api";
                    return View(modelLogin);
                }
            }
            return View(modelLogin);
        }
        public async Task<IActionResult> StudentLogout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            Response.Cookies.Delete("AspNetCore.Cookies");
            return RedirectToAction("Index", "Home");
        }
        public IActionResult FacultyLogin()
        {
            return View();
        }
        [HttpPost, AllowAnonymous]
        public async Task<IActionResult> FacultyLogin(FacultyLoginViewModel modelLogin)
        {
            if (ModelState.IsValid)
            {
                List<FacultyLoginViewModel> lstFaculties = new List<FacultyLoginViewModel>();
                HttpResponseMessage res = await _client.GetAsync("api/LoginAPI/CheckListofFaculties");
                if (res.IsSuccessStatusCode)
                {
                    var result = res.Content.ReadAsStringAsync().Result;
                    lstFaculties = JsonConvert.DeserializeObject<List<FacultyLoginViewModel>>(result);
                    var Data = lstFaculties.FirstOrDefault(u => u.Email == modelLogin.Email);
                    if (Data != null)
                    {
                        bool isValid = (Data.Email == modelLogin.Email && Data.Password == modelLogin.Password);
                        if (isValid)
                        {
                            var userClaims = new List<Claim>
                            {
                                new Claim(ClaimTypes.Email,Data.Email),
                                new Claim(ClaimTypes.Role,"Faculty"),
                                new Claim("FacultyId", Convert.ToString(Data.FacultyId))
                            };
                            var userIdentity = new ClaimsIdentity(userClaims, "Faculty");
                            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(userIdentity));
                            return RedirectToAction("FacultyDashboard", "Home");
                        }
                        else
                        {
                            TempData["errorPassword"] = "Invalid Password";
                            return View(modelLogin);
                        }
                    }
                    else
                    {
                        TempData["errorUserName"] = "Faculty not found!";
                        return View(modelLogin);
                    }
                }
                else
                {
                    TempData["errorApi"] = "Cant connect to Api";
                    return View(modelLogin);
                }
            }
            return View(modelLogin);
        }
        public async Task<IActionResult> FacultyLogout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            Response.Cookies.Delete("AspNetCore.Cookies");
            return RedirectToAction("Index", "Home");
        }
    }
}
