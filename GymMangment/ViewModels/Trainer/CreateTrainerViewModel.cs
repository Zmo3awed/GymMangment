using GymMangment.Entityes;
using GymMangment.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Trainer
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Must Be In EgyptionFormat")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = null!;
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Format")]
        [StringLength(200, ErrorMessage = "Email Can not be longer 200")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "City is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "City Must Be Beteween 3 and 50 (Char)")]
        public string City { get; set; } = null!;
        [Required(ErrorMessage = "Street is required")]
        [StringLength(100, ErrorMessage = "Street Can not Be Longer Than 100 (Char)")]
        public string Street { get; set; } = null!;
        [Range(1, 300, ErrorMessage = "Buildeng Number Must Be Between 1 and 300")]
        [Required(ErrorMessage = "Building Number is required")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Name Must Be Beteween 5 and 50 (Char)")]
        [RegularExpression(@"^[a-zA-Z\s]+$")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Date Of Birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Gender Must Be Male or Female")]
        public Gender Gender { get; set; }
        [Required(ErrorMessage = "Specialties is required")]
        [EnumDataType(typeof(Speciality), ErrorMessage = "Speciality Must Be (StrengthTraining - Nutrition - Yoga ")]
        public Speciality Specialties { get; set; } = default!;
    }
}
