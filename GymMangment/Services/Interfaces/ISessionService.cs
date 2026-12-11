using GymMangment.Entityes;
using GymMangment.ViewModels.Session;

namespace GymMangment.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionIndexViewModel>> GetAllSessionsAsync(CancellationToken ct);
        Task<SessionIndexViewModel?> GetSessionDetailsAsync(int id,CancellationToken ct);
        Task<bool> CreateSessionAsync(SessionCreationViewModel model,CancellationToken ct);
        Task<SessionIndexViewModel?> GetSessionToDeleteAsync(int id,CancellationToken ct);
        Task<bool> DeleteSessionAsync(int id,CancellationToken ct);
        Task<SessionEditViewModel?> GetSessionToUpdateAsync(int id ,CancellationToken ct);
        Task<bool> UpdateSessionAsync(SessionEditViewModel model, CancellationToken ct);
        Task<IEnumerable<Trainer>> TrainerList(CancellationToken ct);
        


    }
}
