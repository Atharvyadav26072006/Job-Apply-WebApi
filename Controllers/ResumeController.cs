using Microsoft.AspNetCore.Mvc;
using RecruitmentAPI.Data;
using RecruitmentAPI.Models;

namespace RecruitmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ResumeController(AppDbContext context,
                                IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpPost("upload")]
        public IActionResult UploadResume(int studentId,
                                          IFormFile file)
        {
            if (file == null)
                return BadRequest("Please upload resume.");

            string folder = Path.Combine(_env.WebRootPath, "resumes");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string fileName = Guid.NewGuid() +
                              Path.GetExtension(file.FileName);

            string path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            Resume resume = new Resume()
            {
                StudentId = studentId,
                ResumePath = "/resumes/" + fileName
            };

            _context.Resumes.Add(resume);
            _context.SaveChanges();

            return Ok(resume);
        }
    }
}