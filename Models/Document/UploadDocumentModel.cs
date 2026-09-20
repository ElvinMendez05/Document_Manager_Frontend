using System.ComponentModel.DataAnnotations;

namespace Document_Manager_Frontend.Models.Document
{
    public class    UploadDocumentModel
    {
        [Required]
        public IFormFile? File { get; set; } 
    }
}
