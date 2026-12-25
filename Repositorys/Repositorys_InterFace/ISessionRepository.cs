using GymSystemManagement.Entitys;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositorys.Repositorys_InterFace
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> condition, CancellationToken ct);

    }
}
