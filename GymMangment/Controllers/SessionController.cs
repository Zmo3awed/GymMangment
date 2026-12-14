using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Session;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace GymMangment.Controllers
{
    [Authorize]

    public class SessionController : Controller
    {

        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session == null)
            {
                return NotFound();
            }
            return View(session);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await List(ct);
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName(nameof(Create))]
        public async Task<IActionResult> CreateSession(SessionCreationViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.CreateSessionAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session Created Successfully";
                    return RedirectToAction("Index");
                }
                TempData["ErrorMessage"] = "Session Faild To Create";
                return RedirectToAction("Index");

            }
            await List(ct);
            return View(model);

        }
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (model == null) return NotFound();
            await List(ct);
            return View(model);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName(nameof(Edit))]
        public async Task<IActionResult> EditeSession(SessionEditViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                if (await _sessionService.UpdateSessionAsync(model, ct))
                {
                    TempData["SuccessMessage"] = "Session Updated Successfully";
                    return RedirectToAction("Index");

                }
                TempData["ErrorMessage"] = "Session Faild To Update";
                return RedirectToAction("Index");

            }
            await List(ct);
            ModelState.AddModelError("", "Can not Update");

            return View(model);
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var model = await _sessionService.GetSessionToDeleteAsync(id, ct);
            if (model == null) return NotFound();
            return View(model);
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            if (await _sessionService.DeleteSessionAsync(id, ct))
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";

                return RedirectToAction("Index");
            }
            
            else
            {
                TempData["ErrorMessage"] = "Session Faild To Delete{";
                return RedirectToAction("Index");
            }
        }
       











        private async Task List(CancellationToken ct)
        {
            var result = await _sessionService.TrainerList(ct);
            ViewBag.Trainers = new SelectList(result, "Id", "Name");

        }


    }
}
