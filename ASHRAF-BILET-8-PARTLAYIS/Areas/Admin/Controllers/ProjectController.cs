using System.Threading.Tasks;
using ASHRAF_BILET_8_PARTLAYIS.Context;
using ASHRAF_BILET_8_PARTLAYIS.Models;
using ASHRAF_BILET_8_PARTLAYIS.ViewModels.ProjectViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASHRAF_BILET_8_PARTLAYIS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectController : Controller
    {
        private readonly AppDbContext _context;

        public ProjectController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            await _sendCategories();
            var projects = await _context.Projects.Include(x => x.Category).Select(x => new ProjectGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                CategoryId = x.CategoryId,
                CategoryName = x.Category.Name,
                ImageUrl = x.ImageUrl,
            }).ToListAsync();

            return View(projects);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await _sendCategories();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProjectCreateVM vm)
        {
            await _sendCategories();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var category = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);
            if (!category)
            {
                ModelState.AddModelError("CategoryId", "Category Not Found");
                return View(vm);
            }

            Project pr = new()
            {
                Name = vm.Name,
                CategoryId = vm.CategoryId,
                ImageUrl = vm.ImageUrl
            };


            await _context.Projects.AddAsync(pr);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            await _sendCategories();
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            ProjectUpdateVM vm = new()
            {
                Id = project.Id,
                Name = project.Name,
                ImageUrl = project.ImageUrl,
                CategoryId = project.CategoryId,
            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Update(ProjectUpdateVM vm)
        {
            await _sendCategories();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var category = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);

            if (!category)
            {
                ModelState.AddModelError("CategoryId", "Category Not Found");
            }

            var project = await _context.Projects.FindAsync(vm.Id);

            if (project == null)
            {
                return NotFound();
            }
            project.Id = vm.Id;
            project.Name = vm.Name;
            project.ImageUrl = vm.ImageUrl;
            project.CategoryId = vm.CategoryId;

            _context.Projects.Update(project);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _sendCategories();
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        private async Task _sendCategories()
        {
            var categories = await _context.Categories.Select(x => new SelectListItem()
            {
                Value = x.Id.ToString(),
                Text = x.Name

            }).ToListAsync();

            ViewBag.Categories = categories;


        }
    }
}
