using GymMangment.Contexts;
using GymMangment.Entityes;
using GymMangment.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangment.Repository.Classes
{
    public class TrainerRepositry :GenaricRepositry<Trainer>, ITrainerRepositry
    {
        public TrainerRepositry(GymContext Context) : base(Context)
        {
        }

        public async Task<bool> AnySessionAsync(int trainerId, CancellationToken ct)
        {
            return await _context.Sessions.AsNoTracking().AnyAsync(s => s.TrainerId == trainerId, ct);
        }
    }
}
