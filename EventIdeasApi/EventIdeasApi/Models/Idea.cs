namespace EventIdeasApi.Models
{
    public class Idea
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ActivityType { get; set; } = string.Empty;
        public string TargetAudience { get; set; } = string.Empty;
        public int Duration { get; set; }
        public string Status { get; set; } = "ממתין לאישור";
    }
}