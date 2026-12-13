namespace StandupBot.Models
{
    public class Standup
    {
        public int StandupID { get; set; }
        public int UserID { get; set; }
        public string Yesterday { get; set; } = string.Empty;
        public string TodayPlan { get; set; } = string.Empty;
        public string Blockers { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        // This connects Standup to User
        public User? User { get; set; }
    }
}