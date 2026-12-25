using GymSystemManagement.Entitys;
using System.Linq.Expressions;

namespace GymSystemManagement.Reposiorty.Repositorys_InterFace
{
    public interface IMemberPlanRepository
    {
        Task<bool>AnyAsync(Expression<Func<MemberPlan,bool>> condition, CancellationToken ct);
    }
}
