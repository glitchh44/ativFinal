using Microsoft.EntityFrameworkCore;
using Universidade.Infrastructure.Persistence;
using Universidade.Application.Interfaces;
using Universidade.Application.Services;
using Universidade.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("SqlServer")
         ?? @"Server=(localdb)\MSSQLLocalDB;Database=UniversityDb;Trusted_Connection=True;MultipleActiveResultSets=true";

builder.Services.AddDbContext<UniversityDbContext>(opt => opt.UseSqlServer(cs));

// Students
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<StudentService>();

// Courses (precisa existir ICourseRepository, CourseRepository, CourseService)
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<CourseService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
