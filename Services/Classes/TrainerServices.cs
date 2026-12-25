using AutoMapper;
using GymSystemManagement.Entitys;
using GymSystemManagement.Repositorys.Repositorys_InterFace;
using GymSystemManagement.Services.InterFace;
using GymSystemManagement.ViewModel.MemberModel;
using GymSystemManagement.ViewModel.TrainerModel;

namespace GymSystemManagement.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        private readonly ISessionRepository _sessionRepository;

        public TrainerServices(ITrainerRepository trainerRepository,IMapper mapper,ISessionRepository sessionRepository)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
            _sessionRepository = sessionRepository;
        }


        #region TrainerViewModel
        public async Task<IEnumerable<TrainerViewModel>> GetTrainerAsync(CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetAllTrainerAsync(ct);
            //Useing Auto Mapper
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainer);
            //Manual Mapper
            //return trainer.Select(m=> new TrainerViewModel()
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone =m.phone,
            //    Gender=m.Gender.ToString(),    
            //});
        }


        #endregion

        #region DetailsTrainer
        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerid, CancellationToken ct = default)
        {
            
            var trainers =await _trainerRepository.FirstOrDetaultAsync(t=>t.Id ==trainerid,ct:ct);
            //Useing Auto Mapper
            return trainers is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainers);
            //Manual Mapper
            //var TrainerDetailsViewModel  = new TrainerDetailsViewModel()
            //{
            // Id= trainers.Id,
            // Name=trainers.Name,
            // Email= trainers.Email,
            // Phone= trainers.phone,
            // Gender=trainers.Gender.ToString(),
            // DateOfBirth=trainers.DateOfBirth.ToShortDateString(),
            // Address=$"{trainers.Address.Building}-{trainers.Address.Street}-{trainers.Address.City}",
            //};
            //return TrainerDetailsViewModel; 
        }
        #endregion

        #region TrainerToUpdate
        public async Task<TrainerUpdateViewModel?> GetTrainerToUpdateAsync(int trainerid, CancellationToken ct = default)
        {
            var trainer=await _trainerRepository.FirstOrDetaultAsync(t=>t.Id== trainerid, ct:ct);
            return trainer is null ? null: _mapper.Map<TrainerUpdateViewModel>(trainer);
        }
        #endregion

        #region CreateTrainer
        public async Task<bool> CreateTrainerAsync(TrainerCreateViewModel model, CancellationToken ct = default)
        {
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!IsOld) return false;
            // Check Email,  Check Phone
           if(await _trainerRepository.AnyAsync(m => m.Email == model.Email, ct))
            return false;
            if(await _trainerRepository.AnyAsync(m => m.Phone == model.Phone, ct))
             return false;
            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate= DateTime.Now;
            return await _trainerRepository.AddAsync(trainer,ct) > 0;
        }
        #endregion
      
        #region UpdateTrainer
        public async Task<bool> UpdateTrainerAsync(int trainerid, TrainerUpdateViewModel model, CancellationToken ct = default)
        {
            //Get Member
            var trainer = await _trainerRepository.FirstOrDetaultAsync(x => x.Id == trainerid, tracking: true, ct: ct);
            if (trainer is null) return false;
            //Check Email_Phone
            if(await _trainerRepository.AnyAsync(t=> t.Email == model.Email && t.Id != trainerid, ct))
             return false;
            if(await _trainerRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != trainerid, ct))
             return false;
            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.UtcNow;
            //Update
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }
        #endregion

        #region  DeleteTrainer
        public async Task<bool> RemoveTrainreAsync(int trainerid, CancellationToken ct = default)
        {
            //One Check Active MemberPlan
            var trainer = await _trainerRepository.FirstOrDetaultAsync(x=> x.Id==trainerid, tracking:true, ct: ct);
            if (trainer is null) return false;
            //Sessions --> Trainer is Restrict , So a Trainer With any Session (Past Or Future) Can'T Be Deleted
            if(await _sessionRepository.AnyAsync(s => s.TrainerId == trainerid,ct))
                return false;
            //Return Count Rows Will
            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        } 
        #endregion
    }
}
