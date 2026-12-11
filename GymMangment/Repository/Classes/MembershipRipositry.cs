using AutoMapper.Execution;
using GymMangment.Contexts;
using GymMangment.Entityes;
using GymMangment.Repository.Interfaces;
using GymMangment.ViewModels.Membership;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangment.Repository.Classes
{
    public class MembershipRipositry  : GenaricRepositry<MemberShip>, IMembershipRepositry
    {

        public MembershipRipositry(GymContext Context) : base(Context) 
        {
        }

        public async Task<DateTime?> GetLastEndDateMembership(int memberId, DateTime now,CancellationToken ct)
        {
            var LastEndDate = await _context.MemberShips.Where(m=>m.MemberId == memberId && m.EndDate >= now)
                .MaxAsync(m=>(DateTime?)m.EndDate,ct);
            return LastEndDate;

        }

        public async Task<bool> HasAnyMembershipAsync(Expression<Func<MemberShip, bool>> predicate,CancellationToken Token)
        {
            var IsThereMembership = await _context.MemberShips.AnyAsync(predicate, Token);
            return IsThereMembership;
        }
        public async Task<IEnumerable<MemberShip?>> GetAllMembershipsAsync(CancellationToken ct) 
        {
            var result = await _context.MemberShips
                .Include(p => p.Plan)
                .Include(m => m.Member)
                .ToListAsync(ct);
            return result;

        }

    }
}
