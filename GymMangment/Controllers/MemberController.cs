using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Member;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangment.Controllers
{
    [Authorize(Roles ="Owner,SuperAdmin")]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachment;

        public MemberController(IMemberService memberService, IAttachmentService attachment)
        {
            _memberService = memberService;
            _attachment = attachment;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetMembersAsync(ct);

            return View(members);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberViewModel == null)
            {
                TempData["ErrorMessage"] = "No Member Found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberViewModel);


        }
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            if (await _memberService.CreateMemberAsync(model, ct))
            {
                TempData["SucsessMessage"] = "Member Created Sucsessfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Member Faild To Create");
                return View(model);
            }


        }
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var ViewModel = await _memberService.GetMemberForEditAsync(id, ct);
            if (ViewModel != null)
            {
                return View(ViewModel);
            }
            else
            {
                TempData["ErrorMessage"] = "No Member Found";
                return RedirectToAction(nameof(Index));

            }

        }
        [ActionName("Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostEdit(MemberEditViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            if (await _memberService.EditMemberAsync(model, ct))
            {
                TempData["SuccessMessage"] = "Member Edited Sucsessfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Member Faild To Edit");
                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var ViewModel = await _memberService.GetMemberDetailsAsync(id, ct);
            if (ViewModel != null)
            {
                return View(ViewModel);
            }
            else
            {
                TempData["ErrorMessage"] = "No Member Found";
                return RedirectToAction(nameof(Index));
            }

        }
        [ActionName("Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostDelete(int id, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View();
            if (await _memberService.DeleteMemberAsync(id, ct))
            {
                TempData["SuccessMessage"] = "Member Deleted Sucsessfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Member Faild To Delete";
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpGet]
        public async Task<IActionResult> Picture(int id ,CancellationToken ct) 
        {
            var path = await _memberService.GetMemberPhotoAsync(id, ct);
            if(string.IsNullOrEmpty(path)) return NotFound();
            var file = _attachment.GetAttachment(path, "MembersFolder");
            if (file == null) return NotFound();
            return File(file.Value.stream, file.Value.contentType);

        }
    }
}
