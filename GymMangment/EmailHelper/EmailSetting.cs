using System.ComponentModel.DataAnnotations;

namespace GymMangment.EmailHelper
{
    public class EmailSetting
    {
        [Display(Name = "Zyad Gym")]
        public string From { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string Host {  get; set; } = default!;
        public int Port { get; set; }

    }
}
