using GymSystemManagement.Entitys;
using System.Linq.Expressions;

namespace GymSystemManagement.Repositorys.Repositorys_InterFace
{
    public interface ITrainerRepository
    {
        // Get All Members
        Task<IEnumerable<Trainer>> GetAllTrainerAsync(CancellationToken ct = default);
        //Send Id Return Details Member  
        Task<Trainer?> FirstOrDetaultAsync(Expression<Func<Trainer, bool>> expression, bool tracking = false, CancellationToken ct = default);
        //Get Trainer Return Rows Will
        Task<int> AddAsync(Trainer entity, CancellationToken ct = default);
        // Check Any Email And Phone 
        //                                 يرجع    يخد
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default);
        //Get Trainer Return Rows Will Update
        Task<int> UpdateAsync(CancellationToken ct = default);
        //Delete
        Task<int> DeleteAsync(Trainer entity, CancellationToken ct = default);
       
    }
}
