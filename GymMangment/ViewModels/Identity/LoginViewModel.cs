using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Identity
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Email is Required")]
        [EmailAddress]
        [MaxLength(100)]
        public string Email {  get; set; } = string.Empty;
        [Required(ErrorMessage = "Password is Required")]
        [DataType(DataType.Password)]   
        [Length(6,50,ErrorMessage = "Password Must Be At least 6 Char")]
        public string Password {  get; set; } = string.Empty;
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}
