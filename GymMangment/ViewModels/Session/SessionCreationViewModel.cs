using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Session
{
    public class SessionCreationViewModel
    {
        [HiddenInput]
        public int Id { get; set; }
        [HiddenInput]
        [Display(Name = "Trainer ")]
        public int TrainerId { get; set; }
        [Required(ErrorMessage = "Description is Required")]
        [Length(5,1000,ErrorMessage = "Must be between 5 and 1000")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Start Date is Required")]
        [Display(Name = "Start Date ")]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "End Date is Required")]
        [Display(Name = "End Date ")]
        public DateTime EndDate { get; set; }
        [Range(1,25 ,ErrorMessage = "Must be between 1 - 25 ")]
        [Required(ErrorMessage = "Capacity is Required")]
        public int Capacity { get; set; }
    }
}
