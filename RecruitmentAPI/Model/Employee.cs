using System.ComponentModel.DataAnnotations;

namespace RecruitmentAPI.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        public int StudentId { get; set; }

        public int ApplicationId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Designation { get; set; }

        public DateTime JoiningDate { get; set; } = DateTime.Now;
    }
}