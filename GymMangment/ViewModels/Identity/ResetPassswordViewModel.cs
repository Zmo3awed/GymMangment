using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Identity
{
    public class ResetPassswordViewModel
    {
        [HiddenInput,Required]
        public string Email { get; set; } = default!;
        [HiddenInput, Required]
        public string Token { get; set; } = default!;
        [Display(Name ="New Password")]
        [Required(ErrorMessage = "New Password Is Requierd")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = default!;
        [Display(Name = "Confirm Password")]
        [Required(ErrorMessage = "Confirm Password Is Requierd")]
        [DataType(DataType.Password)]
        [Compare("NewPassword",ErrorMessage = "Two Passwords Do not Match")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
