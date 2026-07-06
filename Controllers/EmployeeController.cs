using Microsoft.AspNetCore.Mvc;
using RecruitmentAPI.Data;
using RecruitmentAPI.Models;

namespace RecruitmentAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class EmployeeController : ControllerBase
	{
		private readonly AppDbContext _context;

		public EmployeeController(AppDbContext context)
		{
			_context = context;
		}

		[HttpPost("create/{applicationId}")]
		public IActionResult CreateEmployee(int applicationId)
		{
			var application = _context.JobApplications.Find(applicationId);

			if (application == null)
				return NotFound("Application not found");

			var exam = _context.Exams.FirstOrDefault(x => x.ApplicationId == applicationId);

			if (exam == null)
				return BadRequest("Exam not found");

			if (exam.Status != "Pass")
				return BadRequest("Student has not passed exam");

			var student = _context.Users.Find(application.StudentId);

			if (student == null)
				return NotFound("Student not found");

			var employee = new Employee
			{
				StudentId = student.Id,
				ApplicationId = application.Id,
				FullName = student.FullName,
				Email = student.Email,
				Designation = ".NET Developer Intern"
			};

			_context.Employees.Add(employee);
			application.Status = "Selected";

			_context.SaveChanges();

			return Ok("Employee created successfully");
		}

		[HttpGet]
		public IActionResult GetEmployees()
		{
			return Ok(_context.Employees.ToList());
		}
	}
}