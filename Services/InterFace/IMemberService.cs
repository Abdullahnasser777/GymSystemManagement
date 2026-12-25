using GymSystemManagement.ViewModel.MemberModel;

namespace GymSystemManagement.Services.InterFace
{
    public interface IMemberService
    {
        //Get All Mermber [id,Name,Email,Phone,Gender]
        Task<IEnumerable<MemberViewModel>> GetMemberAsync(CancellationToken ct = default);
        //Get Member Details With  Plan [Active,Uncoming] if Exists  
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct =default);
        //Create Member 
        Task<bool> CreateMemberAsync(MemberCreateViewModel model,CancellationToken ct=default);
        //Get Member Details[Email,Phone,Address]
        Task<MemberUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct=default);
        //Send Update 
        Task<bool> UpdateMemberAsync(int id,MemberUpdateViewModel model,CancellationToken ct=default);
        //Get Id Return True Or Fales
        Task<bool> RemoveMemberAsync(int id,CancellationToken ct =default);

    }
}
