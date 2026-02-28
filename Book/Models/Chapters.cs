using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Book.Models
{
    public class Chapters
    {
        [Key]
        public int chapterID { get; set; }

        public int? chap { get; set; }

        [Required]
        [StringLength(255)]
        public string? title { get; set; }

        [StringLength(20000)]
        public string? content { get; set; }

        public int bookID { get; set; }
        public Book? Book{ get; set; }
    }
}
