using GymSystemManagement.ViewModel.PlanModel;

namespace GymSystemManagement.Services.InterFace
{
    public interface IPlanServices
    {
        //Get All  Plan
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        //Get Plan To UpDate
        Task<UpdatePlanViewModel?> GetPlanToUpDateAsync(int planId, CancellationToken ct = default);
        //UpDate Plan 
        Task<bool> UpDatePlanAsync(int id, UpdatePlanViewModel updatePlan, CancellationToken ct = default);

        //Toggle Status

        Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default);
    }
}
