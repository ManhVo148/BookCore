using System.ComponentModel.DataAnnotations;

namespace Book.Models
{
    public class BookModel
    {
        public int? bookID { get; set; }
        [Required(ErrorMessage = "Tên sách không được để trống")]
        [Display(Name = "Tiêu đề")]
        public string? bookTitle { get; set; }
        [Required(ErrorMessage = "Tên tác giả không được để trống")]
        [Display(Name = "Tác giả")]
        public string? bookAuthor { get; set; }

        [Required(ErrorMessage = "Mô tả không được để trống")]
        [Display(Name = "Mô tả")]
        public string? description { get; set; }

        [Required(ErrorMessage = "Giá tiền không được để trống")]
        [Range(1000, double.MaxValue, ErrorMessage = "Giá tiền ít nhất là 1000VND")]
        [Display(Name = "Giá tiền")]
        public double price { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn hình ảnh")]
        [Display(Name = "Hình ảnh")]
        public IFormFile imageFile { get; set; }
 
        public string? imageURL { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thể loại")]
        [Display(Name = "Thể loại")]
        public int? categoryID { get; set; }

        public Category? Category { get; set; }
    }
}
