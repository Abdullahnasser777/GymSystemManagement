using GymSystemManagement.Entitys;
using GymSystemManagement.Repositorys;
using GymSystemManagement.Services.InterFace;
using GymSystemManagement.ViewModel.PlanModel;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanServices _planServices;

        //private readonly GymDbContext _dbcontext = new GymDbContext();
        //private readonly IPlanRepository _planRepository =new PlanRepository();

        public PlanController(IPlanServices planServices)
        {
            
            _planServices = planServices;
        }
        public async Task<IActionResult> Index()
        {
            var planViewModels = await _planServices.GetAllPlansAsync();




            return View(planViewModels);
        }
       
        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            if (id <= 0) 
            { 
                TempData["Error_Message"] = "Plan Can Not Be Edited";
            return RedirectToAction(nameof(Index));
            }
            var PlanResult =await _planServices.GetPlanToUpDateAsync(id, ct);
            if (PlanResult == null) 
            {
                TempData["ErrorMessage"] = "This Plan Can Not Be Edited";
                return Redirect(nameof(Index));
            }
            else 
            {
            return View(PlanResult);
            }

        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id , UpdatePlanViewModel updatedPlan ,CancellationToken ct)
        {
            if (!ModelState.IsValid) 
            return View(updatedPlan);
            var UpDatePlanResult = await _planServices.UpDatePlanAsync(id, updatedPlan, ct); 
             
            if (UpDatePlanResult)
            {
                TempData["Success_Message"] = "PLan UpDate SuccessFully"; 
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan  Failed To Update"); 
                return View(updatedPlan) ;
            }
        }
        #endregion

        [HttpPost]
        public async Task<IActionResult> ToggleStatus([FromRoute]int id ,CancellationToken ct) 
        {
            var result=await _planServices.ToggleStatusAsync(id,ct);
            if (result)
                TempData["Success_Message"] = "Plan Status Changed";
            else
                TempData["Error_Message"] = "Failed To Change Plan Status";
            return RedirectToAction(nameof(Index));
        }
    }
}
