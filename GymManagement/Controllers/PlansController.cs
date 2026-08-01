using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.PlanViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;

//using GymManagement.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    [Authorize]
    public class PlansController : Controller
    {
        //private readonly GymDbContext dbContext;
        //private readonly IPlanRepository PlanRepository = new PlanRepository();

        private readonly IPlanService planService;
        public PlansController(IPlanService planService)
        {
            this.planService = planService;
        }

        //Index Action
        //Get BaseUral/Plans/Index -> Listing All Plans
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await planService.GetAllPlansAsync(ct));

        //Details Action
        //Get BaseUral/Plans/Details/1
        [HttpGet]
        public async Task<IActionResult> Details(CancellationToken ct , int id)
        {
            var plan = await planService.GetPlanByIdAsync(id , ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan not found. ";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await planService.GetPlanToUpdateAsync(id, ct);
            if (plan is null)
            {
                TempData["ErrorMessage"] = "Plan cannot be edited (not found, inactive or has active membership).";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await planService.UpdatePlanAsync(id,model,ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Update Successfully.";
            else
                TempData["ErrorMessage"] = "Plan Failed To Update";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var result = await planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed To Toggle Plan Status";
            return RedirectToAction(nameof(Index));

        }
    }
}
