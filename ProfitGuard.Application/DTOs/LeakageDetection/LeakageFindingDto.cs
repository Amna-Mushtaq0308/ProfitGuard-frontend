namespace ProfitGuard.Application.DTOs.LeakageDetection
{
    public class LeakageFindingDto
    {
        public int FindingId { get; set; }

        public string FindingType { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Severity { get; set; } = string.Empty;

        public decimal EstimatedLoss { get; set; }

        public DateTime DetectedAt { get; set; }

        public string Recommendation { get; set; } = string.Empty;
    }
}

