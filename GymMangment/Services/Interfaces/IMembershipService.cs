using GymMangment.Entityes;
using GymMangment.ViewModels.Membership;

namespace GymMangment.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipsIndexViewModel?>> GetAllMembershipsAsync(CancellationToken ct);
        Task<IEnumerable<MemberListViewModel?>> GetAllowMembersAsync(CancellationToken ct);
        Task<IEnumerable<PlanListViewModel?>> GetAllowPlansAsync(CancellationToken ct);
        Task<bool> CreateMembershipAsync(MembershipCreationViewModel model , CancellationToken ct);
        Task<bool> CancelMembershipAsync(int  membershipId,CancellationToken ct);

    }
}
