namespace ServiceFlow.Business.DTOs
{
    public class DashboardDto
    {
        // Current logged-in role
        public string CurrentRole { get; set; }
            = string.Empty;

        // =========================================================
        // GENERAL / ADMIN / SALES STATISTICS
        // =========================================================

        public int CustomerCount { get; set; }

        public int ProductCount { get; set; }

        public int ServiceJobCount { get; set; }

        public int OpenJobCount { get; set; }

        public int PendingJobCount { get; set; }

        public int InProgressJobCount { get; set; }

        public int CompletedJobCount { get; set; }

        public int CancelledJobCount { get; set; }

        public int OverdueJobCount { get; set; }

        public int UpcomingJobCount { get; set; }

        public int TodayJobCount { get; set; }

        public int TechnicianCount { get; set; }

        // =========================================================
        // INVENTORY
        // =========================================================

        public int LowStockProductCount { get; set; }

        public int OutOfStockProductCount { get; set; }

        // =========================================================
        // WARRANTY
        // =========================================================

        public int ExpiredWarrantyCount { get; set; }

        public int ExpiringSoonWarrantyCount { get; set; }

        // =========================================================
        // FINANCIAL
        // =========================================================

        public decimal TotalJobValue { get; set; }

        // =========================================================
        // CHARTS
        // =========================================================

        public Dictionary<string, int> JobsByStatus { get; set; }
            = new();

        public Dictionary<string, int> JobsByPriority { get; set; }
            = new();

        // =========================================================
        // RECENT JOBS
        // =========================================================

        public List<ServiceJobDto> RecentJobs { get; set; }
            = new();
    }
}