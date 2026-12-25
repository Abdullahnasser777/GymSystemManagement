using GymSystemManagement.Services.InterFace;
using GymSystemManagement.ViewModel.MemberModel;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemManagement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        #region ViewMember
        // Get All Member
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetMemberAsync(ct);
            return View(members);
        }

        //Get Member Details 
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return Redirect(nameof(Index));
            }
            return View(member);
        }
        #endregion

        #region Create_Member
        //Get Created
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        //Post Created
        [HttpPost]
        public async Task<IActionResult> Create(MemberCreateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            // Model State 
            var result = await _memberService.CreateMemberAsync(model, ct);
            // Service
            if (result)
            //True-->Redirect Action Index
            {
                TempData["SuccessMessage"] = "[Member_Created]";
                return RedirectToAction(nameof(Index));
            }
            //False-->View + Invalid Model
            else
            {
                ModelState.AddModelError(string.Empty, "[Email] Or [Phone_Number] Or [Date_Of_Birth] InValid");
                return View(model);

            }
        }
        #endregion

        #region Edit_Member
        //Get Member
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id, CancellationToken ct) 
        {
            var member=await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null) 
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        //Edit Post Member
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id,MemberUpdateViewModel model ,CancellationToken ct) 
        {
            // Check Model State    
            if (!ModelState.IsValid) return View(model);

            //Call Service
        var result=await _memberService.UpdateMemberAsync(id,model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member UpDated";
                return RedirectToAction(nameof(Index));
            }
            else 
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Member");
                return View(model);
            }
        }
        #endregion

        #region Delete Member
        [HttpGet]
        public async Task<ActionResult> Delete(int id, CancellationToken ct) 
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
            }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute]int id, CancellationToken ct) 
        {   
            //Service
            if(id <= 0) 
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            var result=await _memberService.RemoveMemberAsync(id, ct);
            if (result) 
                TempData["SuccessMessage"] = "Member Deleted";
            else 
                TempData["ErrorMessage"] = "Can Not Delete This Member";
                return RedirectToAction(nameof(Index));

        }
        #endregion
    }
}
