using GymMangment.EmailHelper;
using GymMangment.Services.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GymMangment.Services.Classes
{
    public class MailService : Interfaces.IMailService
    {
        private readonly EmailSetting _settings;
        public MailService(IOptions<EmailSetting> settings)
        {
            _settings = settings.Value;
        }
        public async Task SendResetPasswordEmail(Email email, CancellationToken ct)
        {
            // prepare the message 
            var message = new MimeMessage() 
            {
                Subject = email.Subject
                
            };
            message.From.Add(new MailboxAddress("Zyad Gym", _settings.From));
            message.To.Add(MailboxAddress.Parse(email.To)); // parse string to this MailboxAddress because you do not know who Will send to it 
            message.Body = new TextPart("html")
            {
                Text = email.Body
            };
            // open connection 
            using var connection = new SmtpClient();
            await connection.ConnectAsync(_settings.Host, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls, ct);
            await connection.AuthenticateAsync(_settings.From,_settings.Password,ct);
            await connection.SendAsync(message,ct);


        }
    }
}
