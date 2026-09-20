using Document_Manager_Frontend.Models.Document;
using Document_Manager_Frontend.Models.Dtos;
using Document_Manager_Frontend.Service.Interface;
using System.Net.Http.Headers;
using System.Net.Mime;

namespace Document_Manager_Frontend.Services.ApiClient
{
    public class DocumentService : IDocumentService
    {
        private readonly ApiClient _apiClient;
        private readonly IHttpClientFactory _factory;
        private readonly IHttpContextAccessor _context;

        public DocumentService(
            ApiClient apiClient,
            IHttpClientFactory factory,
            IHttpContextAccessor context)
        {
            _apiClient = apiClient;
            _factory = factory;
            _context = context;
        }

        public async Task<List<DocumentDto>> GetMyDocumentsAsync()
        {
            var response = await _apiClient
                .GetAsync("api/documents/my-documents");

            if (!response.IsSuccessStatusCode)
                return new List<DocumentDto>();

            return await response.Content
                .ReadFromJsonAsync<List<DocumentDto>>() ?? new();
        }

        public async Task<bool> UploadAsync(UploadDocumentModel model)
        {
                using var content = new MultipartFormDataContent();

                using var stream = model.File!.OpenReadStream();
                using var fileContent = new StreamContent(stream);

                fileContent.Headers.ContentType =
                    new MediaTypeHeaderValue(model.File.ContentType);

                content.Add(fileContent, "File", model.File.FileName);

                var response = await _apiClient
                    .PostMultipartAsync("api/documents/upload", content);

                var body = await response.Content.ReadAsStringAsync();

                Console.WriteLine("Status: " + response.StatusCode);
                Console.WriteLine("Body: " + body);
                
                return response.IsSuccessStatusCode;

        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var response = await _apiClient
                .DeleteAsync($"api/documents/{id}");

            return response.IsSuccessStatusCode;
        }

        public async Task<FileResponse> GetFileAsync(Guid id)
        {
            var response = await _apiClient
                .GetAsync($"api/documents/{id}/preview");

            if (!response.IsSuccessStatusCode)
                return null;

            return new FileResponse
            {
                Bytes = await response.Content.ReadAsByteArrayAsync(),
                ContentType = response.Content.Headers.ContentType?.ToString()
                              ?? "application/octet-stream"
            };

            //var response = await _apiClient
            //    .GetAsync($"api/documents/{id}/preview");

            //return await response.Content.ReadAsByteArrayAsync();
        }
    }
}
