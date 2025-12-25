using EntityFrameworkProject.Data;
using Microsoft.AspNetCore.Mvc;

namespace EntityFrameworkProject.Components
{
    namespace EntityFrameworkProject.Components
    {
        public class SliderViewComponent : ViewComponent
        {
            private readonly AppDbContext _context;

            public SliderViewComponent(AppDbContext context)
            {
                _context = context;
            }

            public IViewComponentResult Invoke()
            {
                var sliders = _context.Sliders.ToList();
                return View(sliders);
            }
        }
    }
}
