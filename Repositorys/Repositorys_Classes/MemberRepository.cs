using GymSystemManagement.Contexts;
using GymSystemManagement.Entitys;
using GymSystemManagement.Reposiortys.Repositorys_InterFace;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositorys.Repositorys_Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        //1 Call DbContext
        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member model, CancellationToken ct = default)
        {
            _dbContext.Members.Add(model);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        
          => await _dbContext.Members.AnyAsync(expression, ct);

        public async Task<int> DetaultAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            //Get Member Rows Will Delete
            return await SaveAsync(ct);
        }

        public async Task<Member?> FirstOrDetaultAsync(Expression<Func<Member, bool>> expression, bool tracking = false, CancellationToken cancellationToken = default)
        {
            IQueryable<Member> Query = _dbContext.Members;
            if (!tracking) 
                Query=Query.AsNoTracking();
            return await Query.FirstOrDefaultAsync(expression, cancellationToken);
        }

        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct = default)
            =>await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        public async Task<Member?> GetMemberByIdWithCurrentOrUpComingMemberPlanAsync(int id,DateTime now,CancellationToken ct = default)
        {
          return await _dbContext.Members.AsNoTracking()
                .Include(m => m.Membersubscriptions
                         .Where(ms => ms.EndDate > now)
                         .OrderBy(ms=>ms.StartDate)
                         .Take(1))
                         .ThenInclude(ms=>ms.Plan)
                         .FirstOrDefaultAsync(m=>m.Id==id,ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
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
