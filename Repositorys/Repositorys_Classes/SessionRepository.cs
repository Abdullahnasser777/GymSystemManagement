using GymSystemManagement.Contexts;
using GymSystemManagement.Entitys;
using GymSystemManagement.Repositorys.Repositorys_InterFace;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositorys.Repositorys_Classes
{
    public class SessionRepository :ISessionRepository
    {
        private readonly GymDbContext _dbContext;
        public SessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> condition, CancellationToken ct)
        {
            return await _dbContext.Sessions.AnyAsync(condition, ct);
        }

    }
}
