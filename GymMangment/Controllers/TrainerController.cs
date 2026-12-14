using GymMangment.Contexts;
using GymMangment.Services.Classes;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Trainer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace GymMangment.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _service;

        public TrainerController(ITrainerService service)
        {
            _service = service;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _service.GetAllTrainersAsync(ct);
            return View(trainers);
        }
        [HttpGet]
        public IActionResult Create(CancellationToken ct)
        {
            return View();
        }
        [HttpPost]
        [ActionName("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTrainer(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _service.SaveTrainerAsync(model, ct);
            if (result)
            {
                TempData["SucsessMessage"] = "Trainer Created Sucsessfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Trainer Faild To Create");
                return View(model);
            }
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _service.GetTrainerDetailsAsync(id, ct);
            if (trainer is not null)
            {
                return View(trainer);


            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _service.GetTrainerForEditAsync(id, ct);
            if (trainer is not null)
            {
                return View(trainer);
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }



        }
        [HttpPost]
        [ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTrainer(EditTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _service.UpdateTrainerAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Updated Sucsessfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Trainer Faild To Update");
                return View(model);
            }
        }
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _service.GetTrainerForDelet(id, ct);
            if (trainer is not null)
            {
                return View(trainer);
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Not Found or Has Sessions";
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _service.DeleteTrainerAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted Sucsessfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Not Found or Has Sessions";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
