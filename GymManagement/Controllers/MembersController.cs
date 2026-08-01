using System.Threading.Tasks;
using GymManagement.BLL.Services.Attachment;
using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class MembersController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        public MembersController(IMemberService memberService, IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
        }

        #region Get Member Photo
        [HttpGet]
        public async Task<IActionResult> Picture(int id)
        { 
            var member = await memberService.GetMemberDetailsByIdAsync(id);
            if (member == null || string.IsNullOrWhiteSpace(member.Photo)) 
                return NotFound();

            var result = attachmentService.GetFile(member.Photo, "MembersPhoto");
            if (result == null) return NotFound();

            return File(result.Value.stream, result.Value.contentType);
        }
        #endregion

        // Get BaseUrl/Members/Index
        // Index - List all members
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await memberService.GetAllMemberAsync(ct);
            return View(members);
        }

        // Get BaseUrl/Members/MemberDetails/{id}
        // MemberDetails Show one member is details
        public async Task<IActionResult> MemberDetails(int id , CancellationToken ct) 
        {
            // Get Member By Id
            var member = await memberService.GetMemberDetailsByIdAsync(id, ct);

            // Check Is Member Null => Return Index With Message
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            // Member Is Not Null => Return View Data
            return View(member);
        }

        // Get BaseUrl/Members/HealthRecordDetails/{id}
        // HealthRecordDetails - Show one member is details
        public async Task<IActionResult> HealthRecordDetails(int id, CancellationToken ct)
        {
            // Get Health Record By Member
            var result = await memberService.GetMemberHealthRecordAsync(id, ct);

            // Check Is Health Record  Null => Return Index With Message
            if (result is null)
            {
                TempData["ErrorMessage"] = "Health Record Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
            // Health Record  Is Not Null => Return View Data
        }

        #region Create Member

        // Get BaseUrl/Members/Create
        // Create -Show empty form

        [HttpGet]
        public IActionResult Create() => View();

        // Get BaseUrl/Members/Create {Member}
        // CreateMember - Submit form

        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel model , CancellationToken ct)
        { 
            if (!ModelState.IsValid) return View(nameof(Create), model);

            var result = await memberService.CreateMemberAsync(model, ct);
            if (result)
                TempData["SuccessMessage"] = "Member Created Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Create Member";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit Member

        // Get BaseUrl/Members/Edit/{id}
        // Edit - Displays Edit form
        [HttpGet]
        public async Task<IActionResult> EditMember(int Id, CancellationToken ct)
        { 
            var member = await memberService.GetMemberToUpdateAsync(Id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Is Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        // Post BaseUrl/Members/Edit {Member}
        // Edit - Submit form
        public async Task<IActionResult> EditMember([FromRoute] int id, MemberToUpdateViewModel model, CancellationToken ct)
        { 
            if (!ModelState.IsValid) return View(model);

            var result = await memberService.UpdateMemberDetailsAsync(id, model, ct);
            if (result)
                TempData["SuccessMessage"] = "Member Update Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Update Member";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete Member

        // Get BaseUrl/Members/Delete/{id}
        // Delete - Show Form

        [HttpGet]
        public async Task<IActionResult> Delete (int id, CancellationToken ct)
        { 
            var member = await memberService.GetMemberDetailsByIdAsync(id, ct);
            if (member == null) 
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        // Get BaseUrl/Members/DeleteConfirmed/{id}
        // DeleteConfirmed - Submit Form

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct)
        {
            var result = await memberService.RemoveMemberAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            else
                TempData["ErrorMessage"] = "Failed To Delete Member";
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
