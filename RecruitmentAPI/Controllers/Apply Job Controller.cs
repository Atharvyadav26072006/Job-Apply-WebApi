using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecruitmentAPI.Data;
using RecruitmentAPI.Models;

namespace RecruitmentAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ApplicationController : ControllerBase
	{
		private readonly AppDbContext _context;
		private readonly IWebHostEnvironment _env;

		public ApplicationController(AppDbContext context, IWebHostEnvironment env)
		{
			_context = context;
			_env = env;
		}

		// Student Apply Job
		//[Authorize(Roles = "Student")]
		[HttpPost("apply")]
		public IActionResult ApplyJob(int studentId, int jobId, IFormFile resume)
		{
			if (resume == null)
			{
				return BadRequest("Resume is required");
			}

			// Check Student
			var student = _context.Users.Find(studentId);
			if (student == null)
			{
				return NotFound("Student not found");
			}

			// Check Job
			var job = _context.Jobs.Find(jobId);
			if (job == null)
			{
				return NotFound("Job not found");
			}

			// Prevent duplicate application
			var alreadyApplied = _context.JobApplications
				.FirstOrDefault(x => x.StudentId == studentId && x.JobId == jobId);

			if (alreadyApplied != null)
			{
				return BadRequest("You have already applied for this job.");
			}

			string folderPath = Path.Combine(_env.WebRootPath, "resumes");

			if (!Directory.Exists(folderPath))
			{
				Directory.CreateDirectory(folderPath);
			}

			string fileName = Guid.NewGuid() + Path.GetExtension(resume.FileName);
			string filePath = Path.Combine(folderPath, fileName);

			using (var stream = new FileStream(filePath, FileMode.Create))
			{
				resume.CopyTo(stream);
			}

			var application = new JobApplication
			{
				StudentId = studentId,
				JobId = jobId,
				ResumePath = "/resumes/" + fileName,
				Status = "Pending"
			};

			_context.JobApplications.Add(application);
			_context.SaveChanges();

			return Ok("Job applied successfully");
		}

		// HR View All Applications
		//[Authorize(Roles = "HR")]
		[HttpGet("all")]
		public IActionResult GetApplications()
		{
			var applications = from app in _context.JobApplications
							   join student in _context.Users
							   on app.StudentId equals student.Id

							   join job in _context.Jobs
							   on app.JobId equals job.Id

							   select new
							   {
								   ApplicationId = app.Id,
								   StudentName = student.FullName,
								   StudentEmail = student.Email,
								   JobTitle = job.JobTitle,
								   Resume = app.ResumePath,
								   Status = app.Status,
								   AppliedDate = app.AppliedDate
							   };

			return Ok(applications.ToList());
		}

		// HR Review Application
		//[Authorize(Roles = "HR")]
		// HR Review Application
		//[Authorize(Roles = "HR")]
		[HttpPut("review/{id}")]
		public IActionResult ReviewApplication(int id, string status)
		{
			var application = _context.JobApplications.Find(id);

			if (application == null)
			{
				return NotFound("Application not found");
			}

			if (status != "Approved" && status != "Rejected")
			{
				return BadRequest("Status only Approved or Rejected allowed");
			}

			application.Status = status;
			_context.SaveChanges();

			return Ok(new
			{
				Message = "Application reviewed successfully",
				ApplicationId = application.Id,
				Status = application.Status
			});
		}

	}
}