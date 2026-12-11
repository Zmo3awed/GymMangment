using GymMangment.Repository.Interfaces;
using GymMangment.ViewModels.Home;

namespace GymMangment.Services.Interfaces
{
    public interface IHomeService
    {
        Task<HomeIndexViewModel> GetDashBord(CancellationToken ct);
    }
}
