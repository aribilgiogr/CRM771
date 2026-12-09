using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Activities;
using Core.Concretes.DTOs.Leads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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

        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var result = await service.ImportFromFileAsync(file);
                if (!result.IsSuccess)
                {
                    TempData["Errors"] = result.Errors ?? [];
                }
            }
            else
            {
                TempData["Errors"] = new string[] { "Dosya geçerli değil!" };
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, Authorize(Roles = "SalesPerson")]
        public async Task<IActionResult> Assign(string id)
        {
            var result = await service.PickLeadAsync(id, User);
            if (!result.IsSuccess)
            {
                TempData["Errors"] = result.Errors ?? [];
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(string id)
        {
            var lead = await service.GetLeadByIdAsync(id);
            if (lead == null)
            {
                TempData["Errors"] = new string[] { "İlgili veri bulunamadı!" };
                return RedirectToAction(nameof(Index));
            }
            return View(lead);
        }

        public IActionResult AddActivity(string id)
        {
            var model = new LeadActivityCreateDto
            {
                RelatedLeadId = id
            };
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddActivity(LeadActivityCreateDto model)
        {
            model.AssignedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            ModelState.Remove("AssignedUserId");
            if (ModelState.IsValid)
            {
                var result = await service.AddActivityAsync(model);
                if (result.IsSuccess)
                {
                    return RedirectToAction(nameof(Details), new { id = model.RelatedLeadId });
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
