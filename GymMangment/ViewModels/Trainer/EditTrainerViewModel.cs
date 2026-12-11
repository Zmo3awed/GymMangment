using GymMangment.Entityes;
using GymMangment.ViewModels.Member;
using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Trainer
{
    public class EditTrainerViewModel :MemberEditViewModel
    {
        [Required(ErrorMessage = "Specialties is required")]
        [EnumDataType(typeof(Speciality), ErrorMessage = "Speciality Must Be (StrengthTraining - Nutrition - Yoga ")]
        public Speciality Specialties { get; set; } = default!;

    }
}
