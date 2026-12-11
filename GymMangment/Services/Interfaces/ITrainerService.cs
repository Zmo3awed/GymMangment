using GymMangment.Entityes;
using GymMangment.ViewModels.Trainer;

namespace GymMangment.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerBasicViewModel>> GetAllTrainersAsync(CancellationToken ct);
        Task<bool> SaveTrainerAsync(CreateTrainerViewModel model,CancellationToken ct);
        Task<DetailsTrainerViewModel?> GetTrainerDetailsAsync(int id ,CancellationToken ct);
        Task<EditTrainerViewModel?> GetTrainerForEditAsync(int id, CancellationToken ct);
        Task<bool> UpdateTrainerAsync(EditTrainerViewModel model, CancellationToken ct);
        Task<TrainerBasicViewModel> GetTrainerForDelet(int id, CancellationToken ct);
        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct);
    }
}
