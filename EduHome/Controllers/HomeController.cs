using EduHome.Context;
using EduHome.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace EduHome.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var teachers = await _context.Teachers.ToListAsync();

            var teacherVMs = teachers.Select(t => new TeacherVM
            {
                FullName = t.FullName,
                Rank = t.Rank,
                ImageUrl = t.ImageUrl
            }).ToList();

            HomeVM model = new HomeVM
            {
                Teachers = teacherVMs
            };

            return View(model);
        }
    }
}