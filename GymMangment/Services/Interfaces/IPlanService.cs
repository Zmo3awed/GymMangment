using GymMangment.ViewModels.Plan;
using Microsoft.EntityFrameworkCore.Query;

namespace GymMangment.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetPlansAsync(CancellationToken ct);
        Task<EditPlanViewModel> GetPlanByIdToEditAsync(int id, CancellationToken ct);
        Task<bool> UpdatePlanAsync(int id ,EditPlanViewModel model,CancellationToken ct);
        Task<bool> UpdateToggelStatusAsync(int id, CancellationToken ct);

    }
}
