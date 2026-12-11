using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Trainer
{
    public class TrainerBasicViewModel
    {
        public int Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Specialization { get; set; } = default!;
        public string Address { get; set; } = default!;


    }
}
