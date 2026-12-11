using GymMangment.Entityes;
using Microsoft.AspNetCore.Routing.Matching;
using System.Linq.Expressions;

namespace GymMangment.Repository.Interfaces
{
    public interface IMembershipRepositry : IGenaricRepositry<MemberShip>
    {
        Task<bool> HasAnyMembershipAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken Token);
        Task<DateTime?> GetLastEndDateMembership(int memberId, DateTime now, CancellationToken ct);
        Task<IEnumerable<MemberShip?>> GetAllMembershipsAsync(CancellationToken ct);
        
    }
}
