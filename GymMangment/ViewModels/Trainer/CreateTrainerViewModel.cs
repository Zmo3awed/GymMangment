using GymMangment.Entityes;
using GymMangment.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Trainer
{
    public class CreateTrainerViewModel : CreateMemberViewModel
    {
        [Required(ErrorMessage = "Specialties is required")]
        [EnumDataType(typeof(Speciality), ErrorMessage = "Speciality Must Be (StrengthTraining - Nutrition - Yoga ")]
        public Speciality Specialties { get; set; } = default!;
    }
}
