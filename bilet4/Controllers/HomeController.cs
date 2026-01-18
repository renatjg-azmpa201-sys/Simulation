using System.Linq;
using System.Threading.Tasks;
using bilet4.Data;
using bilet4.Models;
using bilet4.ViewModels.UIViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace bilet4.Controllers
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
            var viewModel = await _context.Teams
                .Include(t => t.Profession) // Profession-u da yükl?
                .Select(t => new HomeVM
                {
                    Profession = t.Profession,
                    Team = t
                })
                .ToListAsync();

            return View(viewModel);
        }

    }
}
