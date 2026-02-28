using System.ComponentModel.DataAnnotations;

namespace Book.Models
{
    public class ChangePassModel
    {
      
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu cũ")]
        public string oldPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        public string newPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        [Compare("newPassword", ErrorMessage = "Mật khẩu không giống")]
        public string ConfirmPassword { get; set; }
    }
}
