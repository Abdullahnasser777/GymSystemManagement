using GymSystemManagement.Contexts;
using GymSystemManagement.Entitys;
using Microsoft.EntityFrameworkCore;

namespace GymSystemManagement.Repositorys
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cat =default!)
        => await _dbContext.Plans.AsNoTracking().ToListAsync();

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
          return await  _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(Plan plan, CancellationToken ct = default)
        {
            //_dbContext.Plans.Update(plan);
            try
            {
                return await _dbContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }     
        }
    }
}
