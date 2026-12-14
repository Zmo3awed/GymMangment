using GymMangment.Contexts;
using GymMangment.DataSeeding;
using GymMangment.EmailHelper;
using GymMangment.Entityes;
using GymMangment.Extensions;
using GymMangment.Mapper;
using GymMangment.Repository.Classes;
using GymMangment.Repository.Interfaces;
using GymMangment.Repository.IRepositry;
using GymMangment.Services.Classes;
using GymMangment.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymMangment
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);





            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymContext>(
             op => op.UseSqlServer(
                 builder.Configuration.GetConnectionString("DeafultConnection")
                 ));


            builder.Services.AddScoped<IPlanRepositry, PlanRepositry>();
            builder.Services.AddScoped<IMembershipRepositry, MembershipRipositry>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepositry, MemberRepositry>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddAutoMapper(s => s.AddProfile<MapperProfile>());
            builder.Services.AddScoped(typeof(IGenaricRepositry<>), typeof(GenaricRepositry<>));
            builder.Services.AddScoped<ITrainerRepositry, TrainerRepositry>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IMembershipRepositry, MembershipRipositry>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<ISessionRepositry, SessionRepositry>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IHomeService, HomeService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddTransient<IMailService, MailService>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 4;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

            }
                )
                .AddEntityFrameworkStores<GymContext>()
                .AddDefaultTokenProviders(); // only configer that you need to make it manualy
            // You Could Change Configrations 
            builder.Services.Configure<DataProtectionTokenProviderOptions>
                (
                options =>
                {
                    options.TokenLifespan = TimeSpan.FromHours(2);
                }
                );
            builder.Services.Configure<EmailSetting>(builder.Configuration.GetSection("EmailSetting"));

            var app = builder.Build();

            await app.MigratPendingAndSeedDataAsync();



            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
