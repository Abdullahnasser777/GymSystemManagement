using GymSystemManagement.Entitys;

namespace GymSystemManagement.Reposiorty.Repositorys_InterFace
{
    public interface IPlanRepository
    {
       Task <IEnumerable<Plan>> GetAllAsync(CancellationToken cat = default!);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
 