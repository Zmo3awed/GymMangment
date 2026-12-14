using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using System.Runtime.CompilerServices;

namespace GymMangment.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _service;

        public MembershipController(IMembershipService service)
        {
            _service = service;
        }
        public async Task<IActionResult> Index(CancellationToken ct) 
        {
            var model = await _service.GetAllMembershipsAsync(ct);
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? MemberId,CancellationToken ct) 
        {
            await GetDropDownList(ct);
            return View(new MembershipCreationViewModel { MemberId = MemberId ?? 0 , StartDate = DateTime.Now});


        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public async Task<IActionResult> CreateMembersip(MembershipCreationViewModel model,CancellationToken ct) 
        {
            if (ModelState.IsValid) 
            {
                var result  = await _service.CreateMembershipAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfuly";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Membership Can not Be Created");
              
            }
            // Need to Have The Lists
            await GetDropDownList(ct);
            return View(model);


        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int Id ,CancellationToken ct)
        {
            var result = await _service.CancelMembershipAsync(Id, ct);
            if (result) 
            {
                TempData["SuccessMessage"] = "Membership Canseld";
                return RedirectToAction(nameof(Index));
            }
            else 
            {
                ModelState.AddModelError("", "Can not Cancel This Membership");
                return RedirectToAction(nameof(Index));
            }
        }




        private async Task GetDropDownList(CancellationToken ct) 
        {
            ViewBag.Plans = new SelectList(await _service.GetAllowPlansAsync(ct),"Id","Name");
            ViewBag.Members = new SelectList(await _service.GetAllowMembersAsync(ct),"Id","Name");
       
        }        

         
    }
}
