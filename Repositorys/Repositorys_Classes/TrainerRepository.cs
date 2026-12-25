using GymSystemManagement.Contexts;
using GymSystemManagement.Entitys;
using GymSystemManagement.Repositorys.Repositorys_InterFace;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositorys.Repositorys_Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Trainer>> GetAllTrainerAsync(CancellationToken ct = default)
        => await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);

        public async Task<Trainer?> FirstOrDetaultAsync(Expression<Func<Trainer, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Trainer> Query =tracking? _dbContext.Trainers:_dbContext.Trainers.AsNoTracking();
            return await Query.FirstOrDefaultAsync(expression,ct);
        }
        public async Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(entity);
            return await SaveAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
            => await _dbContext.Trainers.AsNoTracking().AnyAsync(expression, ct);

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        public async Task<int> DeleteAsync(Trainer entity, CancellationToken ct = default)
        {
            _dbContext.Trainers.Remove(entity);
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
