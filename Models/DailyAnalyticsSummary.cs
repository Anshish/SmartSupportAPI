using System.ComponentModel.DataAnnotations;

namespace SmartSupportAPI.Models
{
    public class DailyAnalyticsSummary
    {
        [Key]
        public DateTime LogDate { get; set; }
        public long TotalTickets { get; set; }
        public long NegativeCount { get; set; }
        public long PositiveCount { get; set; }
        public double NegativeRatio { get; set; }
    }
}