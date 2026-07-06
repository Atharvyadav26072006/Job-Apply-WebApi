namespace RecruitmentAPI.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public int JobId { get; set; }

        public string ResumePath { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime AppliedDate { get; set; } = DateTime.Now;
    }
}