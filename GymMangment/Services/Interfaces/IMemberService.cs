using GymMangment.ViewModels.Member;

namespace GymMangment.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>>GetMembersAsync(CancellationToken ct);
        Task<MemberDetailsViewModel?>GetMemberDetailsAsync(int id, CancellationToken ct);
        Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct);
        Task<MemberEditViewModel?> GetMemberForEditAsync(int id, CancellationToken ct);
        Task<bool> EditMemberAsync(MemberEditViewModel member, CancellationToken ct);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct);
        Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct);
    }
}
