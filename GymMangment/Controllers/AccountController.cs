using GymMangment.EmailHelper;
using GymMangment.Entityes;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Reflection.Metadata.Ecma335;

namespace GymMangment.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationUser> userManager ,SignInManager<ApplicationUser> signInManager,IMailService mailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
        }
        public IActionResult Login()  => View();


        [HttpPost,ValidateAntiForgeryToken]
        [ActionName (nameof(Login))]
        public async Task<IActionResult> LoginPost(LoginViewModel model) 
        {
            if(!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null) 
            {
                // check the password
                var result = await _signInManager.PasswordSignInAsync(user, model.Password,model.RememberMe,true);


                if (result.Succeeded) 
                {
                    return RedirectToAction("Index", "Home");
                }
                if (result.IsLockedOut) 
                {
                    ModelState.AddModelError("", "Your Account Lockedout Please Try Again Later");
                    return View(model);
                }
            }
            ModelState.AddModelError("", "There is a problem in Email or Password");
            return View(model);

            
        



        }

        [HttpPost,ValidateAntiForgeryToken,Authorize]
        public async Task<IActionResult> LogOut() 
        {
             await _signInManager.SignOutAsync(); // delete Cokkie from storage 
             return RedirectToAction(nameof(Login));

        }
        [HttpGet]
        public IActionResult AccessDenied() => View ();

        [HttpGet]
        public IActionResult ForgotPassword() => View ();

        [HttpPost]

        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model ,CancellationToken ct) 
        {
            if(!ModelState.IsValid) return View (model);

            var user =  await _userManager.FindByEmailAsync(model.Email);
            if(user is not null) 
            {
                //Create Url that has reset password page url = base + controller + action + email as input + Token to be Uniqe 
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var url = Url.Action("ResetPassword", "Account", new {email = user.Email , token = token },Request.Scheme);

                //send the email with this url 
                var Email = new Email()
                {
                    Subject = "Reset Password",
                    To = user.Email!,
                    Body = EmailTemblet.ResetPassword(user.FirstName, url!)
                };
                await _mailService.SendResetPasswordEmail(Email,ct);


            }
            return RedirectToAction(nameof(CheckInbox));

            
        }
        public IActionResult CheckInbox() => View ();

        //ResetPassWordAction
        [HttpGet]
        public IActionResult ResetPassword(string email ,string token) 
        {
            if (email is null || token is null)
                return BadRequest();
            return View (new ResetPassswordViewModel() { Email = email,Token = token});

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("ResetPassword")]
        public async Task<IActionResult> ResetPasswordPost(ResetPassswordViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            if(model == null)
                return RedirectToAction(nameof(Login));
            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user == null)
                return RedirectToAction(nameof(Login));
           var result =  await _userManager.ResetPasswordAsync(user,model.Token,model.NewPassword);
            if (result.Succeeded) 
            {
                TempData["SuccessMessage"] = "Password Changed Successfuly";
                return RedirectToAction(nameof(Login));
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", $"{error.Description}");
            return View(model);
        }

    }
}
