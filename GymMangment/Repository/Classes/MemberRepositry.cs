using GymMangment.Contexts;
using GymMangment.Entityes;
using GymMangment.Repository.Interfaces;
using GymMangment.ViewModels.Member;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangment.Repository.Classes
{
    public class MemberRepositry : GenaricRepositry<Member>, IMemberRepositry
    {

        public MemberRepositry(GymContext context) : base(context)
        {
   
        }

        public async Task<Member> GetMemberByIdWithActiveMembershipAsync(int id, DateTime now, CancellationToken ct)
        {
            var memberDetails = await _context.Members.AsNoTracking()
                .Include(m => m.MemberSupscription
                .Where(ms => ms.EndDate > now)
                .OrderBy(ms => ms.StartDate)
                .Take(1))// first active or upcoming membership 
                .ThenInclude(p => p.Plan)
                .FirstOrDefaultAsync(p => p.Id == id, ct);
            return memberDetails ?? null!;


        }

        public async Task<string?> GetPhotoPathAsync(int id, CancellationToken ct)
        {
           return await _context.Members.Where(m => m.Id == id).Select(m => m.Photo).FirstOrDefaultAsync(ct);
           
        }


    }
}
