// ============================================================
//  ApplicationController.cs
//  ASP.NET Web API (.NET Framework 4.x)
//  NuGet: Install-Package Microsoft.AspNet.WebApi.OwinSelfHost
// ============================================================

using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using JobPortalAPI.Models;
using JobPortalAPI.Data;
using JobPortalAPI.Enums;

namespace JobPortalAPI.Controllers
{
    [RoutePrefix("api/application")]
    public class ApplicationController : ApiController
    {
        private readonly JobPortalDbContext _context = new JobPortalDbContext();

      
        // POST api/application/upload-resume
        // Upload resume file — returns file path
        
        [HttpPost]
        [Route("upload-resume")]
        [Authorize(Roles = "User")]
        public async Task<IHttpActionResult> UploadResume()
        {
            try
            {
                if (!Request.Content.IsMimeMultipartContent())
                    return BadRequest("Please upload a file.");

                // Save to ~/Resumes/ folder inside project
                string resumeFolder = System.Web.Hosting.HostingEnvironment
                              .MapPath("~/Resumes/");

                if (!Directory.Exists(resumeFolder))
                    Directory.CreateDirectory(resumeFolder);

                var provider = new MultipartFormDataStreamProvider(resumeFolder);
                await Request.Content.ReadAsMultipartAsync(provider);

                // Rename file to unique name (avoid conflicts)
                foreach (var file in provider.FileData)
                {
                    string originalName = file.Headers.ContentDisposition.FileName.Trim('"');
                    string extension = Path.GetExtension(originalName);
                    string newFileName = Guid.NewGuid() + extension;
                    string newFilePath = Path.Combine(resumeFolder, newFileName);

                    File.Move(file.LocalFileName, newFilePath);

                    return Ok(new { resumePath = "/Resumes/" + newFileName });
                }

                return BadRequest("No file received.");
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // POST api/application/apply
        // Apply for a job (User only)
        // ────────────────────────────────────────────────────
        [Authorize]
        [HttpPost]
        [Route("apply")]
       
        public IHttpActionResult ApplyJob([FromBody] ApplyDto dto)
        {
            try
            {
                if (dto == null || dto.JobId == 0 || string.IsNullOrWhiteSpace(dto.ResumePath))
                    return BadRequest("JobId and ResumePath are required.");

                // ✅ Get UserId from JWT token — never from body
                var identity = User.Identity as ClaimsIdentity;
                int userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                // ✅ Duplicate application check
                bool alreadyApplied = _context.Applications
                    .Any(a => a.UserId == userId && a.JobId == dto.JobId);

                if (alreadyApplied)
                    return BadRequest("You have already applied for this job.");

                // Check job exists and is active
                var job = _context.Jobs
                    .FirstOrDefault(j => j.JobId == dto.JobId && j.IsActive);

                if (job == null)
                    return BadRequest("This job is no longer available.");

                var application = new Application
                {
                    UserId = userId,
                    JobId = dto.JobId,
                    ResumePath = dto.ResumePath,
                    CoverLetter = dto.CoverLetter,
                    Status = "Applied",
                    AppliedDate = DateTime.Now
                };

                _context.Applications.Add(application);

                // ✅ Auto-create notification for user
                _context.Notifications.Add(new Notification
                {
                    UserId = userId,
                    Message = "Your application for '" + job.Title + "' has been submitted successfully.",
                    IsRead = false,
                    Type = "Application",
                    CreatedDate = DateTime.Now
                });

                _context.SaveChanges();

                return Ok(new { message = "Application submitted successfully!" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // GET api/application/user/{userId}
        // Get all applications by logged-in user
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("user/{userId:int}")]
        [Authorize(Roles = "User")]
        public IHttpActionResult GetUserApplications(int userId)
        {
            try
            {
                // ✅ Security: user can only see their own applications
                var identity = User.Identity as ClaimsIdentity;
                int tokenUserId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                if (tokenUserId != userId)
                    return StatusCode(HttpStatusCode.Forbidden);

                var applications = _context.Applications
                    .Where(a => a.UserId == userId)
                    .Select(a => new
                    {
                        a.ApplicationId,
                        a.JobId,
                        JobTitle = a.Job.Title,
                        Location = a.Job.Location,
                        a.ResumePath,
                        a.Status,
                        a.AppliedDate,
                        a.UpdatedDate
                    })
                    .OrderByDescending(a => a.AppliedDate)
                    .ToList();

                return Ok(applications);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // PUT api/application/status/{id}
        // Admin updates application status
        // ────────────────────────────────────────────────────
        [HttpPut]
        [Route("status/{id:int}")]
        [Authorize(Roles = "Admin")]
        public IHttpActionResult UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
            try
            {
                var application = _context.Applications.Find(id);
                if (application == null)
                    return NotFound();

                // Validate status value
                if (!Enum.TryParse<ApplicationStatus>(dto.Status, out ApplicationStatus newStatus))
                    return BadRequest("Invalid status value.");


                application.Status = dto.Status;
                application.UpdatedDate = DateTime.Now;

                // ✅ Auto-notify user when status changes
                var job = _context.Jobs.Find(application.JobId);
                string jobTitle = job != null ? job.Title : "your applied job";

                _context.Notifications.Add(new Notification
                {
                    UserId = application.UserId,
                    Message = "Your application for '" + jobTitle + "' is now: " + dto.Status,
                    IsRead = false,
                    Type = "Status Update",
                    CreatedDate = DateTime.Now
                });

                _context.SaveChanges();

                return Ok(new { message = "Status updated to: " + dto.Status });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }

    // ── DTOs ──────────────────────────────────────────────────
    public class ApplyDto
    {
        public int JobId { get; set; }
        public string ResumePath { get; set; }
        public string CoverLetter { get; set; }
    }

    public class UpdateStatusDto
    {
        public string Status { get; set; }
    }
}
