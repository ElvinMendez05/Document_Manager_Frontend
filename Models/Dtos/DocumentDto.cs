namespace Document_Manager_Frontend.Models.Dtos
{
    public class DocumentDto
    {
        public Guid Id { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
