using GymMangment.EmailHelper;

namespace GymMangment.Services.Interfaces
{
    public interface IMailService
    {
        Task SendResetPasswordEmail(Email email,CancellationToken ct);
    }
}
