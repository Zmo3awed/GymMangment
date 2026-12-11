using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace GymMangment.ViewModels.Member
{
    public class MemberEditViewModel : MemberInputViewModel
    {
        [HiddenInput]
        public int Id { get; set; }
        [ReadOnly(true)]
        public string Name { get; set; } = null!;
    }
}
