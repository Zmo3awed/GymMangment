using GymMangment.Entityes;
using GymMangment.ViewModels.Member;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace GymMangment.Repository.Interfaces
{
    public interface IMemberRepositry : IGenaricRepositry<Member>
    {
        Task<Member> GetMemberByIdWithActiveMembershipAsync(int id, DateTime now,CancellationToken ct);
        Task<string?> GetPhotoPathAsync(int id,CancellationToken ct);
    }
}
