using AutoMapper;
using GymSystemManagement.Reposiorty.Repositorys_InterFace;
using GymSystemManagement.Services.InterFace;
using GymSystemManagement.ViewModel.PlanModel;

namespace GymSystemManagement.Services.Classes
{
    public class PlanServices : IPlanServices
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberPlanRepository _memberPlanRepository;
        private readonly IMapper _mapper;

        public PlanServices(IPlanRepository planRepository,IMemberPlanRepository memberPlanRepository,IMapper mapper)
        {
            _planRepository = planRepository;
            _memberPlanRepository = memberPlanRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync();
            //Useing Auto Mapper
            return _mapper.Map<IEnumerable<PlanViewModel>>(plans);
            //Manual Mapper
            //var plansViewModel = plans.Select(p => new PlanViewModel()
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Price = p.Price,
            //    DurationDays = p.DurationDays,
            //    Description = p.Description,
            //    IsActive = p.IsActive,
            //});
            //return plansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpDateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan == null)
            {
                return null;
            }

            if (!plan.IsActive)
            {
                return null;
            }
            bool hasActiveMemberPlan = await HasActiveMemberPlanAsync(planId, ct);
            if (hasActiveMemberPlan)
            {
                return null;
            }
            //Useing Auto Mapper
            return _mapper.Map<UpdatePlanViewModel>(plan);
            //Manual Mapper
            //var planviewModel = new UpdatePlanViewModel()
            //{
            //    Name = plan.Name,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays,
            //    Price = plan.Price,
            //};
            //return planviewModel;
        }

        private async Task<bool> HasActiveMemberPlanAsync(int planId, CancellationToken ct)
        {
            return await _memberPlanRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.UtcNow, ct);
        }

        public async Task<bool> UpDatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
            {
                return false;
            }

            var hasActiveMemberPlan = await HasActiveMemberPlanAsync(id, ct);
            if (hasActiveMemberPlan)
            {
                return false;
            }
            //plan.Price = updatedPlan.Price;
            //plan.Description = updatedPlan.Description;
            //plan.DurationDays = updatedPlan.DurationDays;
            _mapper.Map(updatedPlan,plan);
            plan.UpdatedAt = DateTime.Now;
            //var result=  await _planRepository.UpdateAsync(ct);
            //return result > 0;
            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if(plan is null) return false;
            //Active + Active MemberPlan xxxxxxxxxxx
            //Active + Has No Active MemberPlan -> InActive
            //InActive ->  Active 
             if(plan.IsActive && await HasActiveMemberPlanAsync(id , ct)) return false;

             plan.IsActive = !plan.IsActive;
            plan.UpdatedAt=DateTime.UtcNow;
            // انا كد خلصت ابعت بقا الشغل الي الداتا بيز
            return await  _planRepository.UpdateAsync(ct) > 0;
        }
    }
}
