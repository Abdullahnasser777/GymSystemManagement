using GymSystemManagement.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystemManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext _dbcontext = new GymDbContext();
        public async Task<IActionResult> Index() 
        {
            var plans = await _dbcontext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
