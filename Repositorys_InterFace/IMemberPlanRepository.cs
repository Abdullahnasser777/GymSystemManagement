using GymSystemManagement.Entitys;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositorys
{
    public interface IMemberPlanRepository
    {
        Task<bool>AnyAsync(Expression<Func<MemberPlan,bool>> condition, CancellationToken ct);
    }
}
