using System.Net.Mime;

namespace GymMangment.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream stream,string FileName,string FolderName, CancellationToken ct);
        bool DeleteAttachment(string FileName,string FolderName);
        (Stream stream, string contentType)? GetAttachment(string FileName,string FolderName);
  
    }
}
