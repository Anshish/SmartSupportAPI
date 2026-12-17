namespace SmartSupportAPI.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string CustomerEmail { get; set; }=string.Empty;
        public string Description { get; set; }=string.Empty;
        public string? Sentiment { get; set; }
        public double? ConfidentScore { get; set; }
        public string? KeyPhrases { get; set; }
        public string Status { get; set; }="Pending_Analysis";
        public DateTime CreatedAt { get; set; }=DateTime.Now;
    }
}