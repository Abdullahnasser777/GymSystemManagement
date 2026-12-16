using GymSystemManagement.Entitys;
using GymSystemManagement.Repositorys;
using GymSystemManagement.ViewModel.PlanModel;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemManagement.Controllers
{
    public class PlanController : Controller
    {
        //private readonly GymDbContext _dbcontext = new GymDbContext();
        //private readonly IPlanRepository _planRepository =new PlanRepository();
        private readonly IPlanRepository _planRepository;
        private readonly IMemberPlanRepository _memberPlanRepository;
        public PlanController(IPlanRepository planRepository, IMemberPlanRepository memberPlanRepository)
        {
            _planRepository = planRepository;
            _memberPlanRepository = memberPlanRepository;
        }
        public async Task<IActionResult> Index()
        {
            //TempData["Success_Message"] = "Welcome To Success";
            var Message = TempData["Error_Message"];
            var plans = await _planRepository.GetAllAsync();
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id=p.Id,
                Name=p.Name,
                Price=p.Price,
                DurationDays=p.DurationDays,
                Description=p.Description,
                IsActive=p.IsActive,
            });
            return View(plansViewModel);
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
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan ==null)
            {
                TempData["Error_Message"] = "Plan Can Not Be Edited";
            return RedirectToAction(nameof(Index));
            }
            
            if (!plan.IsActive)
            {
                TempData["Error_Message"] = "Plan Can Not Be Edited";
            return RedirectToAction(nameof(Index));
            }
            
            var hasActiveMemberPlan = await _memberPlanRepository.AnyAsync(m => m.PlansId == id && m.EndDate > DateTime.UtcNow, ct);
            if (hasActiveMemberPlan)
            {
                TempData["Error_Message"] = "Plan Can Not Be Edited";
            return RedirectToAction(nameof(Index));
            }

            ViewBag.Message = "Welcome To Back";
            var planviewmodel = new UpdatePlanViewModel()
            {
                Name=plan.Name,
                Description=plan.Description,   
                DurationDays=plan.DurationDays,
                Price=plan.Price,
            };
            return View(planviewmodel);

        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id , UpdatePlanViewModel updatedPlan ,CancellationToken ct)
        {
            if (!ModelState.IsValid) 
            return View(updatedPlan);
            var plan = await _planRepository.GetPlanByIdAsync(id, ct); 
            
            if(plan == null || !plan.IsActive)
            {
                TempData["Error_Message"] = "This Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMemberPlan = await _memberPlanRepository.AnyAsync(m => m.PlansId == id && m.EndDate > DateTime.Now ,ct);
            if (hasActiveMemberPlan)
            {
                TempData["Error_Message"] = "This Plan Can Not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            plan.Price= updatedPlan.Price;
            plan.Description= updatedPlan.Description;
            plan.DurationDays= updatedPlan.DurationDays; 
            plan.UpdatedAt= DateTime.Now;
           var result=await _planRepository.UpdateAsync(plan, ct) ;
            if (result==0)
            {
                ModelState.AddModelError(string.Empty, "Plan  Failed To Update"); 
                return View(updatedPlan) ;
            }
            else
            {
                TempData["Success_Message"] = "PLan UpDate SuccessFully"; 
                return RedirectToAction(nameof(Index));
            }
        }
        #endregion
    }
}
