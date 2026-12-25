using GymSystemManagement.Entitys;
using System.Linq.Expressions;

namespace GymSystemManagement.Reposiortys.Repositorys_InterFace
{
    public interface IMemberRepository
    {
        // Get All Members
        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct = default);
        // Get Member With Plan 
        Task <Member?> GetMemberByIdWithCurrentOrUpComingMemberPlanAsync(int id,DateTime now,CancellationToken ct = default);
        //Get Member Return Rows Will
        Task<int> AddAsync(Member model,CancellationToken ct=default);
        // Check Any Email And Phone 
        //                                 يرجع    يخد
        Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default);
        //Send Id Return Details Member  
        Task<Member?> FirstOrDetaultAsync(Expression<Func<Member,bool>> expression,bool tracking =false,CancellationToken cancellationToken =default);
        //Get Member Return Rows Will Update
        Task<int> UpdateAsync(CancellationToken ct = default);
        //Delete
        Task<int> DetaultAsync(Member member,CancellationToken ct=default);

    
    }
}
