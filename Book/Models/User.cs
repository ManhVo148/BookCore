using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Book.Models
{
    public class User
    {
        public int userID { get; set; }
        [Required]
        [Display(Name = "Họ tên")]
        public string userName { get; set; }
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string userMail { get; set; }

        [Required]
        [Display(Name = "Số điện thoại")]
        [Phone]
        public string? phone { get; set; }

        [AllowNull]
        [Display(Name = "Địa chỉ")]
        public string? address { get; set; }

        [Required]
        [Display(Name = "Mật khẩu")]
        public string password { get; set; }

 
        [Display(Name = "Tiền")]
        public double balance { get; set; }

        [Display(Name = "Quyền hạn")]
        public int roleID { get; set; }
        public List<BuyBook>? buyBooks { get; set; }
        public Role Role { get; set; }
    }
}
