
using Microsoft.AspNetCore.Mvc;
using GymMangment.Repository.IRepositry;
using GymMangment.Repository.Interfaces;
using GymMangment.Entityes;
using System.Diagnostics.Eventing.Reader;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Plan;
using Microsoft.AspNetCore.Authorization;

namespace GymMangment.Controllers

{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _service;




        #region Code With Repositry Pattern


        public PlanController(IPlanService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {

            ViewData["Title"] = "Plans";

            var ViewPlanModel = await _service.GetPlansAsync(ct);

            return View(ViewPlanModel);

        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            ViewData["Title"] = "Edit Plan";
            var plan = await _service.GetPlanByIdToEditAsync(id, ct);

            if (plan == null)
            {

                TempData["ErrorMessage"] = "This Plan Can not Edit";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(plan);
            }


        }
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        // 1] View Data / TempData
        // 2] ModelState
        // 3] ViewModel
        [Authorize(Roles = "SuperAdmin")]

        public async Task<IActionResult> Edit([FromRoute] int id, EditPlanViewModel Updatedplan, CancellationToken ct)
        {
            // Check on ModelState
            if (!ModelState.IsValid) return View(Updatedplan);

            var result = await _service.UpdatePlanAsync(id, Updatedplan, ct);

            if (result)
            {
                TempData["SucsessMessage"] = "Plan Updated Sucsessfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Faild To Update");
                return View(nameof(Index));

            }
        }
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        [Authorize(Roles = "SuperAdmin")]

        public async Task<IActionResult> ToggelStatus([FromRoute] int id, CancellationToken ct)
        {
            var result  = await _service.UpdateToggelStatusAsync(id, ct);

            if (result) 
                TempData["SucsessMessage"] = "Stutus Changed Successfuly";
            else
                TempData["ErrorMessage"] = "Faild To Change";

            return RedirectToAction(nameof(Index));
        }

        #endregion


    }

}
