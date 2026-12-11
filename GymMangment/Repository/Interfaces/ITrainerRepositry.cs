using GymMangment.Entityes;

namespace GymMangment.Repository.Interfaces
{
    public interface ITrainerRepositry : IGenaricRepositry<Trainer>
    {
        Task<bool> AnySessionAsync(int trainerId, CancellationToken ct);
    }
}
