using System.Threading.Tasks;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.PL.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionsController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Sessions = await sessionService.GetAllSessionsAsync(ct);
            return View(Sessions);
        }

        #region Create

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropDownListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownListAsync();
                return View(model);
            }

            var result = await sessionService.CreateSessionAsync(model, ct);
            if (result.success)
            {
                TempData["SuccessMessage"] = "Session Created";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.error;
            await PopulateDropDownListAsync();
            return View(model);
        }

        private async Task PopulateDropDownListAsync()
        {
            ViewBag.Trainers = new SelectList(await sessionService.GetTrainersForDropDownAsync(), "Id", "Name");
            ViewBag.Categories = new SelectList(await sessionService.GetCategoriesForDropDownAsync(), "Id", "CategoryName");
        }

        #endregion

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await sessionService.GetSessionByIdAsync(id, ct);

            if (result.success)
                return View(result.value);
            else
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }

        }

        #region Edit

        [HttpGet]

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await sessionService.GetSessionToUpdateAsync(id, ct);
            if (result.success)
            {
                ViewBag.Trainers = new SelectList(await sessionService.GetTrainersForDropDownAsync(), "Id", "Name");
                return View(result.value);
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]

        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Trainers = new SelectList(await sessionService.GetTrainersForDropDownAsync(), "Id", "Name");
                return View(model);
            }

            var result = await sessionService.UpdateSessionAsync(id, model, ct);
            if (result.success)
            {
                TempData["SuccessMessage"] = "Session Updated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
                ViewBag.Trainers = new SelectList(await sessionService.GetTrainersForDropDownAsync(), "Id", "Name");
                return View(model);
            }
        }
        #endregion

        #region Delete

        [HttpGet]

        public async Task<IActionResult> Delete(int id , CancellationToken ct)
        {
            var result = await sessionService.GetSessionByIdAsync(id);
            if (result.success)
            {
                return View(result.value);
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct)
        { 
            var result = await sessionService.RemoveSessionAsync(id , ct);

            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success ? "SessionDeleted" : result.error;
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
