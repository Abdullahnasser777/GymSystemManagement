using GymSystemManagement.Services.Classes;
using GymSystemManagement.Services.InterFace;
using GymSystemManagement.ViewModel.MemberModel;
using GymSystemManagement.ViewModel.TrainerModel;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemManagement.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerServices _trainerServices;

        public TrainerController(ITrainerServices trainerServices)
        {
            _trainerServices = trainerServices;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        
            //Get All Trainer
             =>View(await _trainerServices.GetTrainerAsync(ct));
        #region Details_Trainer
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var trainer = await _trainerServices.GetTrainerDetailsAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "[Trainer is Not Found]";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }
        #endregion

        #region Create_Trainer
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(TrainerCreateViewModel model, CancellationToken ct) 
        {
            if (!ModelState.IsValid) return View(model);
            // Model State 
            var result = await _trainerServices.CreateTrainerAsync(model, ct);
            // Service
            if (!result)
            //True-->Redirect Action Index
            {
                ModelState.AddModelError(string.Empty, "[Can Not Create Trainer]");
                return View(model);
            }
            //False-->View + Invalid Model
            else
            {
                TempData["SuccessMessage"] = "[Trainer Created Successfully]";
                return RedirectToAction(nameof(Index));

            }
        }
        #endregion

        #region Edit_Trainer
        //Get Member
        [HttpGet]
        public async Task<IActionResult> Edit( int id, CancellationToken ct)
        {
            var member = await _trainerServices.GetTrainerToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "[Trainer Not Found]";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        //Edit Post Member
        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerUpdateViewModel model, CancellationToken ct)
        {
            // Check Model State    
            if (!ModelState.IsValid) return View(model);

            //Call Service
            var result = await _trainerServices.UpdateTrainerAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "[Failed To Update Trainer]");
                return View(model);     
            }
                TempData["SuccessMessage"] = "[Trainer Updated]";
                return RedirectToAction(nameof(Details), new {id});
        }
        #endregion

        #region Delete_Trainer
        [HttpGet]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerServices.GetTrainerDetailsAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int id, CancellationToken ct)
        {
            var result = await _trainerServices.RemoveTrainreAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Trainer Deleted SuccessFully";
            else
                TempData["ErrorMessage"] = "This Trainer Can Not Be Deleted";
            return RedirectToAction(nameof(Index));

        }
        #endregion

    }
}
