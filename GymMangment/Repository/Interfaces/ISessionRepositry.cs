using GymMangment.Entityes;

namespace GymMangment.Repository.Interfaces
{
    public interface ISessionRepositry : IGenaricRepositry<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainersAsync(CancellationToken ct);
    }
}
