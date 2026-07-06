namespace RecruitmentAPI.Models
{
    public class Resume
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public string ResumePath { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;
    }
}