using DAL.EntityFramework;
using Domain.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Services.Repository;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// .Net framework will allocate the memory for applicationDbContext class
builder.Services.AddDbContext<ApplicationDbContext>
    (tm => tm.UseSqlServer(builder.Configuration.GetConnectionString("CollegeConnection"), b => b.MigrationsAssembly("Wipro_CollegeManagementSystem")));

// Per call object
builder.Services.AddTransient<IAdminRepository, AdminRepository>();
builder.Services.AddTransient<ILoginRepository, LoginRepository>();
builder.Services.AddTransient<IStudentRepository, StudentRepository>();
builder.Services.AddTransient<IFacultyRepository, FacultyRepository>();
builder.Services.AddTransient<ICourseRepository, CourseRepository>();
builder.Services.AddTransient<IClassScheduleRepository, ClassScheduleRepository>();
builder.Services.AddTransient<IGradeRepository, GradeRepository>();

builder.Services.AddHttpClient("FacultyApiClient", client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("ApiAddress"));
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});

// Add authentication services with multiple schemes
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Login/DefaultLogin/";
        options.AccessDeniedPath = "/Login/AccessDenied/";
    })
    .AddCookie("AdminCookie", options =>
    {
        options.LoginPath = "/Login/AdminLogin/";
        options.AccessDeniedPath = "/Login/AdminAccessDenied/";
    })
    .AddCookie("StudentCookie", options =>
    {
        options.LoginPath = "/Login/StudentLogin/";
        options.AccessDeniedPath = "/Login/StudentAccessDenied/";
    })
    .AddCookie("FacultyCookie", options =>
    {
        options.LoginPath = "/Login/FacultyLogin/";
        options.AccessDeniedPath = "/Login/FacultyAccessDenied/";
    });

    // Other service configurations
    builder.Services.AddControllersWithViews();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
