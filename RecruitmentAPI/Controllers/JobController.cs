using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentAPI.Data;
using RecruitmentAPI.Models;

namespace RecruitmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly AppDbContext _context;

        public JobController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetJobs()
        {
            return Ok(_context.Jobs.Where(x => x.IsOpen == true).ToList());
        }

        //[Authorize(Roles = "HR")]
        [HttpPost]
        public IActionResult AddJob(Job job)
        {
            _context.Jobs.Add(job);
            _context.SaveChanges();

            return Ok("Job added successfully");
        }
    }
}