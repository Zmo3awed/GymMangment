using GymMangment.Contexts;
using GymMangment.Entityes;
using GymMangment.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace GymMangment.Repository.Classes
{
    public class SessionRepositry : GenaricRepositry<Session>, ISessionRepositry
    {
        public SessionRepositry(GymContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainersAsync(CancellationToken ct)
        {
            return await _context.Sessions.Include(t=>t.Trainer).ToListAsync(ct);
        }

    }
}
