using Microsoft.AspNetCore.Mvc;
using RecruitmentAPI.Data;
using RecruitmentAPI.Models;

namespace RecruitmentAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ExamController : ControllerBase
	{
		private readonly AppDbContext _context;

		public ExamController(AppDbContext context)
		{
			_context = context;
		}

		// HR Send Exam Link
		[HttpPost("send-link")]
		public IActionResult SendExamLink(int applicationId, string examLink)
		{
			var application = _context.JobApplications.Find(applicationId);

			if (application == null)
				return NotFound("Application not found");

			if (application.Status != "Approved")
				return BadRequest("Application must be Approved before sending exam link");

			var exam = new Exam
			{
				ApplicationId = applicationId,
				ExamLink = examLink,
				Status = "Link Sent"
			};

			_context.Exams.Add(exam);

			application.Status = "Exam Link Sent";

			_context.SaveChanges();

			return Ok("Exam link sent successfully");
		}

		// Student Complete Exam
		[HttpPut("complete/{examId}")]
		public IActionResult CompleteExam(int examId)
		{
			var exam = _context.Exams.Find(examId);

			if (exam == null)
				return NotFound("Exam not found");

			exam.Status = "Exam Completed";

			_context.SaveChanges();

			return Ok("Exam completed successfully");
		}

		// HR Add Result
		[HttpPut("result/{examId}")]
		public IActionResult AddResult(int examId, int marks)
		{
			var exam = _context.Exams.Find(examId);

			if (exam == null)
				return NotFound("Exam not found");

			if (exam.Status != "Exam Completed")
				return BadRequest("Student exam is not completed yet");

			exam.Marks = marks;
			exam.Status = marks >= 60 ? "Pass" : "Fail";

			_context.SaveChanges();

			return Ok(new
			{
				Message = "Result updated successfully",
				Marks = exam.Marks,
				Status = exam.Status
			});
		}

		// Student View Exam Link
		[HttpGet("student/{studentId}")]
		public IActionResult GetExamByStudent(int studentId)
		{
			var exams = from exam in _context.Exams
						join app in _context.JobApplications
						on exam.ApplicationId equals app.Id
						where app.StudentId == studentId
						select new
						{
							ExamId = exam.Id,
							ApplicationId = app.Id,
							ExamLink = exam.ExamLink,
							ExamStatus = exam.Status,
							Marks = exam.Marks
						};

			return Ok(exams.ToList());
		}
	}
}