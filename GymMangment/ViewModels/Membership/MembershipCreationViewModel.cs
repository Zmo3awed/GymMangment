using System.ComponentModel.DataAnnotations;

namespace GymMangment.ViewModels.Membership
{
    public class MembershipCreationViewModel
    {
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        [Display(Name = "Plan")]
        public int PlanId { get; set; }
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

    }
}
