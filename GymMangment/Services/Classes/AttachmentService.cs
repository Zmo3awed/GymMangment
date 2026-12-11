using GymMangment.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;
using System.Net.Mime;

namespace GymMangment.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly string[] AllowEx = { ".png", ".jpg", ".jpeg" };
        private readonly ILogger<IAttachmentService> _logger;
        private readonly IWebHostEnvironment _envairoment;
        private const int MaxSize = 5 * 1024 * 1024; // [5Mb]
        public AttachmentService(ILogger<IAttachmentService> logger, IWebHostEnvironment envairoment)
        {
            _logger = logger;
            _envairoment = envairoment;
        }
        public async Task<string?> UploadAsync(Stream stream, string FileName, string FolderName, CancellationToken ct)
        {

            if (stream is null || stream.Length <= 0 || !stream.CanRead || stream.Length > MaxSize)
            {
                _logger.LogWarning($"Data Is Wrong Or Can not Readed{FileName}");
                return null!;
            }
            var extension = Path.GetExtension(FileName).ToLowerInvariant(); // Get Extension with .  ex [.jpg]
            if (!AllowEx.Contains(extension))
            {
                _logger.LogWarning($"{nameof(AllowEx)}: {extension} is not Included");
                return null!;
            }
            //prepare to for uploading 
            //1] Get The Path of it  ~ (this first path get by envairoment type of it is IWapHostEnvairoment So you need To Inject it)/FolderName/FileName.Extenction
            var path = Path.Combine(_envairoment.ContentRootPath, FolderName);
            // Wa Can not Garantee About That FolderName Is Correct so use Directory to create it if not exists
            Directory.CreateDirectory(path); // if not exists will create it 
            //2] Genrate Uniqe File Name 
            var UniqeName = $"{Guid.NewGuid().ToString()}{extension}";
            //3] Create The Full Path 
            var fullPath = Path.Combine(path, UniqeName);
            //Need To Save The File In Attachments
            try
            {
                //open straem with the servir and copy the file to it 
                //1] open it 
                await using var file = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await stream.CopyToAsync(file, ct);
                return fullPath;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex} - Some thing happen in the connection Streaming{FileName}");

                return null!;
            }

        }

        public bool DeleteAttachment(string FileName, string FolderName)
        {
            if (string.IsNullOrEmpty(FileName) || string.IsNullOrEmpty(FolderName)) return false;


            try
            {
                var folderPath = Path.Combine(_envairoment.ContentRootPath, FolderName);
                var fullPath = Path.Combine(folderPath, Path.GetFileName(FileName));
                if (!File.Exists(fullPath)) return false;
                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex} -  Some Thing Happen When Delete This File {FileName}");
                return false;
            }
        }

        public (Stream stream, string contentType)? GetAttachment(string FileName, string FolderName)
        {
            if (string.IsNullOrEmpty(FileName) || string.IsNullOrEmpty(FolderName)) return null!;
            var folderPath = Path.Combine(_envairoment.ContentRootPath, FolderName);
            var fullPath = Path.Combine(folderPath, Path.GetFileName(FileName));
            if (!File.Exists(fullPath)) return null!;
            try
            {
                //open an stream
                var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                var extension = Path.GetExtension(fullPath);
                var contentType = extension switch 
                {

                   ".jpg" or ".jpeg" => "image/jpeg",
                   ".png" => "image/png",
                   _ => "application/octet-stream"
                   
                };
                return (stream, contentType);


            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex} - When Getting {FileName}");
                return null!;   

            }
}
    }
}
