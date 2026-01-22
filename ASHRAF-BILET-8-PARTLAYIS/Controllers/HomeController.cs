using System.Diagnostics;
using ASHRAF_BILET_8_PARTLAYIS.Context;
using ASHRAF_BILET_8_PARTLAYIS.Models;
using ASHRAF_BILET_8_PARTLAYIS.ViewModels.ProjectViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASHRAF_BILET_8_PARTLAYIS.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;


        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IActionResult> Index()
        {
            var project = await _context.Projects.Include(x => x.Category).Select(x => new ProjectGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                CategoryName = x.Category.Name,
                CategoryId = x.CategoryId,
                ImageUrl=x.ImageUrl
            }).ToListAsync();

            return View(project);
        }

     
    }
}
