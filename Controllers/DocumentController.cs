using Document_Manager_Frontend.Filters;
using Document_Manager_Frontend.Models.Document;
using Document_Manager_Frontend.Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Document_Manager_Frontend.Controllers
{
    [JwtSessionAuthorize]
    public class DocumentController : Controller
    {
        private readonly IDocumentService _documentService;

        public DocumentController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        public async Task<IActionResult> Index()
        {
            var documents = await _documentService
                .GetMyDocumentsAsync();

            return View(documents);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(UploadDocumentModel model)
        {
            if (!ModelState.IsValid)
            {
                var documents = await _documentService.GetMyDocumentsAsync();
                return View("Index", documents);
            }

            var success = await _documentService.UploadAsync(model);

            if (!success)
            {
                ModelState.AddModelError("", "Error al subir archivo");

                var documents = await _documentService.GetMyDocumentsAsync();
                return View("Index", documents);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _documentService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Preview(Guid id)
        {
            //var bytes = await _documentService.GetFileAsync(id);
            //return File(bytes, "application/pdf");
            var result = await _documentService.GetFileAsync(id);

            if (result == null || result.Bytes == null || result.Bytes.Length == 0)
                return NotFound();

            return File(result.Bytes, result.ContentType ?? "application/pdf");
        }

        [HttpGet]
        public async Task<IActionResult> PreviewPhoto(Guid id)
        {
            var result = await _documentService.GetFileAsync(id);

            if (result == null || result.Bytes == null || result.Bytes.Length == 0)
                return NotFound();

            return File(result.Bytes, result.ContentType);

            //var bytes = await _documentService.GetFileAsync(id);
            //if (bytes == null || bytes.Length == 0)
            //    return NotFound();

            //return File(bytes, "image/png");

        }

    }
}
