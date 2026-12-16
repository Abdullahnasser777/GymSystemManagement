using GymSystemManagement.Entitys;

namespace GymSystemManagement.Repositorys
{
    public interface IPlanRepository
    {
       Task <IEnumerable<Plan>> GetAllAsync(CancellationToken cat = default!);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(Plan plan, CancellationToken ct = default);
    }
}
 