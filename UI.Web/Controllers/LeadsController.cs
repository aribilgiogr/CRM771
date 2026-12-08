using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Leads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UI.Web.Controllers
{
    [Authorize]
    public class LeadsController : Controller
    {
        private readonly ILeadService service;

        public LeadsController(ILeadService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            return View(service.GetAll(User));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LeadCreateDto model)
        {
            if (ModelState.IsValid)
            {
                var result = await service.CreateAsync(model);
                if (result.IsSuccess)
                {
                    return RedirectToAction(nameof(Index));
                }
                foreach (var err in result.Errors ?? [])
                {
                    ModelState.AddModelError(string.Empty, err);
                }
            }
            return View(model);
        }
    }
}
