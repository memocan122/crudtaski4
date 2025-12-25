using EntityFrameworkProject.Areas.Admin.ViewModels.CategoryVMs;
using EntityFrameworkProject.Data;
using EntityFrameworkProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EntityFrameworkProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<Category> categories = await _context.Categories.OrderByDescending(m => m.Id).Where(c => !c.IsDeleted).ToListAsync();
            IEnumerable<GetAllCategoryVM> getAllcategoryvms = categories.Select(c => new GetAllCategoryVM()
            {
                Name = c.Name,
            });

            return View(getAllcategoryvms);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Category category) 
        {
            if (!ModelState.IsValid) return View();
            bool isExist = await _context.Categories.AnyAsync(c => c.Name.ToLower().Trim() == category.Name.ToLower().Trim());
            if (isExist) 
            {
                ModelState.AddModelError("Name", "Bu Adda Movcuddr!");
                return View();
            }
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

            return View();
        }
    }
}
