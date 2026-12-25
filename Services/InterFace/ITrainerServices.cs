using GymSystemManagement.Entitys;
using GymSystemManagement.ViewModel.TrainerModel;

namespace GymSystemManagement.Services.InterFace
{
    public interface ITrainerServices
    {
        //Get All Mermber [id,Name,Email,Phone,Gender]
        Task<IEnumerable<TrainerViewModel>> GetTrainerAsync(CancellationToken ct = default);
        //Get Member Details[Email,Phone,Address]
        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerid, CancellationToken ct = default);
        Task<TrainerUpdateViewModel?> GetTrainerToUpdateAsync(int trainerid, CancellationToken ct = default);
        //Create Member 
        Task<bool> CreateTrainerAsync(TrainerCreateViewModel model, CancellationToken ct = default);
        //Send Update 
        Task<bool> UpdateTrainerAsync(int trainerid, TrainerUpdateViewModel model, CancellationToken ct = default);
        //Get Id Return True Or Fales
        Task<bool> RemoveTrainreAsync(int trainerid, CancellationToken ct = default);
    }
}
