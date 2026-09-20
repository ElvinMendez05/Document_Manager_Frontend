namespace Document_Manager_Frontend.Models
{
    public class DashboardViewModel
    {
        public double UsedStorageGB { get; set; }
        public double MaxStorageGB { get; set; }
        public double UsedPercentage { get; set; }

        public int TotalDocuments { get; set; }
        public int NewToday { get; set; }

        public string SecurityLevel { get; set; } = "Nivel Alto";

        public List<RecentDocumentVm> RecentDocuments { get; set; } = new();
    }

    public class RecentDocumentVm
    {
        public string FileName { get; set; } = string.Empty;
        public double SizeMB { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

