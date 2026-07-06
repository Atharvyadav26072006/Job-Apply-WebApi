namespace RecruitmentAPI.Models
{
    public class User
    {
        public int Id { get; set; } // UID = Unique id 

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string Role { get; set; } // Student, HR, Admin

        public string? RefreshToken { get; set; } 

        public DateTime? RefreshTokenExpiryTime { get; set; }
    }
}
