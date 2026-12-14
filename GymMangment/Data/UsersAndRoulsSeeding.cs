using GymMangment.Entityes;
using Microsoft.AspNetCore.Identity;

namespace GymMangment.Data
{
    public static class UsersAndRoulsSeeding
    {


        public async static Task UserSeeding (UserManager<ApplicationUser> user
            ,RoleManager<IdentityRole> role, ILogger logger)
        {
           await role.CreateAsync(new IdentityRole("SuperAdmin"));
            await role.CreateAsync(new IdentityRole("Owner"));
            await role.CreateAsync(new IdentityRole("Manager"));


           var Super =new ApplicationUser()
            {
                FirstName = "Zyad",
                LastName = "Mohamed",
                Email = "zyad.mohamed.1577@gmail.com",
                PhoneNumber = "01114195719",
                UserName = "ZyadMo3awed"

            };
           var Owner =new ApplicationUser()
            {
                FirstName = "Sama",
                LastName = "Ahmed",
                Email = "SamaAhmed@gmail.com",
                PhoneNumber = "01514195719",
                UserName = "SamaAhmed"
           
            };
           var Manager02 = new ApplicationUser()
            {
                FirstName = "Mariam",
                LastName = "Ibrahem",
                Email = "MariamIbrahem@gmail.com",
                PhoneNumber = "01014195719",
                UserName = "MariamIbrahem"

            };
           var Manager =  new ApplicationUser()
            {
                FirstName = "Mohamed",
                LastName = "Adel",
                Email = "mohamedadel@gmail.com",
                PhoneNumber = "01114195719",
                UserName = "moadel"

            };

           var result01 = await user.CreateAsync(Super,"123Devolber**#");
           var result02 = await user.CreateAsync(Manager,"P@sw0rd");
           var result03 = await user.CreateAsync(Manager02, "P@sw0rd");
           var result04 = await user.CreateAsync(Owner, "P@sw0rd");


            if(result01.Succeeded)
                await user.AddToRoleAsync(Super, "SuperAdmin");
            if(result02.Succeeded)
                await user.AddToRoleAsync(Owner, "Owner");
            if (result03.Succeeded)
                await user.AddToRoleAsync(Manager, "Manager");
            if (result04.Succeeded)
                await user.AddToRoleAsync(Manager02, "Manager");

            logger.LogInformation("Users and Roles Added");   



        }
        public static async Task AddUserAndAssignToRole(UserManager<ApplicationUser> user
           , ApplicationUser member , string userRole) 
        {
            try
            {
                if (member == null)
                    throw new ArgumentNullException("member");

                var HasMember = user.FindByEmailAsync(member.Email!);
                if (HasMember == null)
                {


                    var result = await user.CreateAsync(member, "P@ssw0rd");
                    if (result.Succeeded)
                        await user.AddToRoleAsync(member, userRole);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex} when add {member} - to role {userRole}");

            }


           
        } 




    }
}

