namespace RecruitmentAPI.Models
{
    public class Exam
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }

        public string ExamLink { get; set; }

        public string Status { get; set; } = "Link Sent";

        public int? Marks { get; set; }
    }
}