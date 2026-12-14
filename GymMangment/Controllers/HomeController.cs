using GymMangment.Models;
using GymMangment.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymMangment.Controllers
{
    [Authorize]

    public class HomeController : Controller
    {
        private readonly IHomeService _service;

        public HomeController(IHomeService service)
        {
            _service = service;
        }

        public async Task<IActionResult>Index(CancellationToken ct)
        {
            var Data =  await _service.GetDashBord(ct);
            return View(Data);

        }

    }
}
