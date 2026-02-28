using System.ComponentModel.DataAnnotations;

namespace Book.Models
{
    public class Category
    {
        public int categoryID { get; set; }
        [Required]
        [Display(Name = "Tên thể loại")]
        public string? categoryName { get; set; }
        public List<Book> Books { get; set; }
    }
}
