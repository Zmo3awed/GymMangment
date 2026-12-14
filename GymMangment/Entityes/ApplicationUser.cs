using Microsoft.AspNetCore.Identity;

namespace GymMangment.Entityes
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public bool IsDeleted { get; set; } 

       
    }
}
