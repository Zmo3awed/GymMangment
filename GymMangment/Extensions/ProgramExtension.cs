using AutoMapper.Execution;
using GymMangment.Contexts;
using GymMangment.DataSeeding;
using GymMangment.Entityes;
using Microsoft.EntityFrameworkCore;
using Member = GymMangment.Entityes.Member;

namespace GymMangment.Extensions
{
    public static class ProgramExtension
    {
        public static async Task MigratPendingAndSeedDataAsync(this WebApplication app)
        {
            // Create Scope To Prepare The DI Container
            var scope = app.Services.CreateScope();
            // Resolve Services That You Will Need
            var context = scope.ServiceProvider.GetRequiredService<GymContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            //check if there is any migrations 
            var pending = await context.Database.GetPendingMigrationsAsync();
            pending.ToList();
            if (pending.ToList().Count > 0)
            {
                await context.Database.MigrateAsync();
            }
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            //await JsonSeeding.SeedingDataAsync<Entityes.Plan>(context, "Plans.json", folderPath, logger);
        }
    }
}
