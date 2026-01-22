using ASHRAF_BILET_8_PARTLAYIS.Context;
using ASHRAF_BILET_8_PARTLAYIS.Models;
using ASHRAF_BILET_8_PARTLAYIS.ViewModels.CategoryViewModels;
using ASHRAF_BILET_8_PARTLAYIS.ViewModels.ProjectViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASHRAF_BILET_8_PARTLAYIS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {

        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
           
            var categories = await _context.Categories.Select(x => new CategoryGetVM()
            {
                Id = x.Id,
                Name = x.Name,
            }).ToListAsync();

            return View(categories);
        }

        [HttpGet]
        public async  Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryCreateVM vm)
        {
            
            if (!ModelState.IsValid)
            {
                return View(vm);
            }


            Category cr = new()
            {
                Name = vm.Name,
            };

            await _context.Categories.AddAsync(cr);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            CategoryUpdateVM vm = new()
            {
                Id = category.Id,
                Name = category.Name
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(CategoryUpdateVM vm)
        {
            
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var category = await _context.Categories.FindAsync(vm.Id);

            if (category == null)
            {
                return NotFound();
            }
            category.Id = vm.Id;
            category.Name = vm.Name;
     
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
