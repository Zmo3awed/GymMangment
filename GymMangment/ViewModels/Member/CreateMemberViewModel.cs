using GymMangment.Entityes;
using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Member
{
    public class CreateMemberViewModel : MemberInputViewModel
    {
        [Required(ErrorMessage = "Photo is Required")]
        public IFormFile PhotoFile { get; set; } = default!;
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50,MinimumLength = 5,ErrorMessage ="Name Must Be Beteween 5 and 50 (Char)" )]
        [RegularExpression(@"^[a-zA-Z\s]+$")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Date Of Birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender),ErrorMessage = "Gender Must Be Male or Female")]
        public Gender Gender { get; set; }

    }
}
