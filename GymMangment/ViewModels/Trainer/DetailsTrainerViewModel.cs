using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Trainer
{
    public class DetailsTrainerViewModel : TrainerBasicViewModel
    {
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public DateOnly HireDate { get; set; } = default!;
    }
}
