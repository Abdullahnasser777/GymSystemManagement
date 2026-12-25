using AutoMapper;
using GymSystemManagement.Entitys;
using GymSystemManagement.Reposiorty.Repositorys_InterFace;
using GymSystemManagement.Reposiortys.Repositorys_InterFace;
using GymSystemManagement.Services.InterFace;
using GymSystemManagement.ViewModel.MemberModel;

namespace GymSystemManagement.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMemberPlanRepository _memberPlanRepository;

        public MemberService(IMemberRepository memberRepository, IMapper mapper,IMemberPlanRepository memberPlanRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _memberPlanRepository = memberPlanRepository;
        }

        public async Task<bool> CreateMemberAsync(MemberCreateViewModel model, CancellationToken ct = default)
        {
            var IsOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!IsOld) return false;
            // Check Email,  Check Phone
            var EmailExists = await _memberRepository.AnyAsync(m => m.Email == model.Email, ct);
            var PhoneExists = await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct);
            if (EmailExists || PhoneExists) return false;
            var member = _mapper.Map<MemberCreateViewModel, Member>(model);
            return await _memberRepository.AddAsync(member) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetMemberAsync(CancellationToken ct = default)
        {
            var member = await _memberRepository.GetAllMemberAsync(ct);
            //Useing Auto Mapper
            return _mapper.Map<IEnumerable<MemberViewModel>>(member);
            //Manual Mapper
            //return member.Select(m=> new MemberViewModel()
            //{
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone =m.phone,
            //    Gender=m.Gender.ToString(),    
            //});
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberByIdWithCurrentOrUpComingMemberPlanAsync(memberId, now, ct);
            if (member is null) return null;
            //Useing Auto Mapper
            return _mapper.Map<MemberDetailsViewModel>(member);
            //Manual Mapper
            //var memberViewModel = new MemberDetailsViewModel()
            //{
            // Id= member.Id,
            // Name=member.Name,
            // Email= member.Email,
            // Phone= member.phone,
            // Gender=member.Gender.ToString(),
            // DateOfBirth=member.DateOfBirth.ToShortDateString(),
            // Address=$"{member.Address.Building}-{member.Address.Street}-{member.Address.City}",
            // PlanName=member.Membersubscriptions.FirstOrDefault()?.Plan.Name,
            // MemberPlanStartDate=member.Membersubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
            // MemberPlanEndDate=member.Membersubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
            // MemberPlanStates=member.Membersubscriptions.FirstOrDefault()?.Status
            //};
            //return memberViewModel; 
        }

        public async Task<MemberUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            //Get Date [Repository]
            var member = await _memberRepository.FirstOrDetaultAsync(m => m.Id == id, cancellationToken: ct);
            //One Check Date
            if (member is not null)
            {
                return _mapper.Map<Member, MemberUpdateViewModel>(member);
            }
            else
            {
                return null;
            }
            // Mapping 
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            //One Check Active MemberPlan
            var hasActiveMemberPlan = await _memberPlanRepository.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct);
            if (hasActiveMemberPlan) return false;
            //Remove
            var member =await _memberRepository.FirstOrDetaultAsync(x => x.Id == id, true, ct);
            //Return Count Rows Will
            return await _memberRepository.DetaultAsync(member, ct) > 0;
        
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberUpdateViewModel model, CancellationToken ct = default)
        {
            //Check Email_Phone
            var EmailExists = await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct);
            if (EmailExists) return false;
            var PhoneExists = await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct);
            if (PhoneExists) return false;
            //Get Member
            var member = await _memberRepository.FirstOrDetaultAsync(x => x.Id == id,true,cancellationToken: ct);
            if(member is null) return false;
            _mapper.Map(model,member);
            member.UpdatedAt = DateTime.UtcNow;
            //Update
            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}
