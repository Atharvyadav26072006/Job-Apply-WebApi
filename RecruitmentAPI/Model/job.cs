namespace RecruitmentAPI.Models
{
    public class Job
    {
        public int Id { get; set; }

        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public string Description { get; set; }
        public string RequiredSkills { get; set; }
        public string Location { get; set; }

        public decimal Salary { get; set; }
        public bool IsOpen { get; set; } = true;
    }
}