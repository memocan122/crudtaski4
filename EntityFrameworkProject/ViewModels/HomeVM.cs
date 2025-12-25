using EntityFrameworkProject.Models;

namespace EntityFrameworkProject.ViewModels
{
    //public class HomeVM
    //{
    //    public IEnumerable<Slider> Sliders { get; set; }
    //    public SliderDetail SliderDetail { get; set; }
    //    public IEnumerable<Product> Products { get; set; }
    //    public IEnumerable<Category> Categories { get; set; }



    //}
    public class HomeVM
    {
        public IEnumerable<Slider> Sliders { get; set; } = new List<Slider>();
        public SliderDetail SliderDetail { get; set; }
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    }

}
