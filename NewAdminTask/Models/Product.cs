using NewAdminTask.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewAdminTask.Models
{
    public class Product : BaseEntity
    {
        [Required(ErrorMessage = "Title is required")]
        [
            StringLength(10, ErrorMessage = "Title cannot be longer than 10 chracters."),
            MinLength(2, ErrorMessage = "Title must be at least 2 chracters long. ")
        ]
        public string Title { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [
           StringLength(250, ErrorMessage = "Title cannot be longer than 250 chracters."),
           MinLength(10, ErrorMessage = "Title must be at least 10 chracters long. ")
       ]
        public string Description { get; set; }
        [Required(ErrorMessage = "Price is required")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Category is required")]
        public Category  Category { get; set; }
        [Required(ErrorMessage = "CategoryId is required")]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Image is required")]
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
    }
}
