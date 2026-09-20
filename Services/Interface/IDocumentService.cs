using Document_Manager_Frontend.Models.Document;
using Document_Manager_Frontend.Models.Dtos;
using System.Net.Mime;

namespace Document_Manager_Frontend.Service.Interface
{
    public interface IDocumentService
    {
        Task<List<DocumentDto>> GetMyDocumentsAsync();
        Task<bool> UploadAsync(UploadDocumentModel model);
        Task<bool> DeleteAsync(Guid id);
        //Task<byte[]> GetFileAsync(Guid id);
        //Task<(byte[] Bytes, string ContentType)> GetFileAsync(Guid id);
        Task<FileResponse> GetFileAsync(Guid id);
    }
}
