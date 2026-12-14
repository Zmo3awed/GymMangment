using AutoMapper.Execution;
using GymMangment.Contexts;
using GymMangment.Data;
using GymMangment.DataSeeding;
using GymMangment.Entityes;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Member = GymMangment.Entityes.Member;

namespace GymMangment.Extensions
{
    public static class ProgramExtension
    {
        public static async Task MigratPendingAndSeedDataAsync(this WebApplication app)
        {
            // Create Scope To Prepare The DI Container
           using var scope = app.Services.CreateScope();
            // Resolve Services That You Will Need
            var context = scope.ServiceProvider.GetRequiredService<GymContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            //check if there is any migrations 
            var pending = await context.Database.GetPendingMigrationsAsync();
            if (pending.Any())
            {
                await context.Database.MigrateAsync();
            }
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await JsonSeeding.SeedingDataAsync<Entityes.Plan>(context, "Plans.json", folderPath, logger);

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
           await UsersAndRoulsSeeding.UserSeeding(userManager,roleManager,logger);
            await UsersAndRoulsSeeding.AddUserAndAssignToRole(userManager,new ApplicationUser()
            {
                FirstName = "Ahmed",
                LastName = "Mohamed",
                Email = "Ahmed@gmail.com",
                PhoneNumber = "01114195788"


            },"SuperAdmin");


        }
    }
}
