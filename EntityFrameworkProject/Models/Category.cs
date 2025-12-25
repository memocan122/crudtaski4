using System.ComponentModel.DataAnnotations;

namespace EntityFrameworkProject.Models
{
    public class Category : BaseEntity
    {
        [Required (ErrorMessage ="Bos Olabilmez")]
        public string Name { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
