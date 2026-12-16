using GymSystemManagement.Contexts;
using GymSystemManagement.Entitys;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositorys
{
    public class MemberPlanRepository : IMemberPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberPlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberPlan, bool>> condition, CancellationToken ct)
        {
            return await _dbContext.MemberPlans.AnyAsync(condition, ct);
        }

        
    }
}
