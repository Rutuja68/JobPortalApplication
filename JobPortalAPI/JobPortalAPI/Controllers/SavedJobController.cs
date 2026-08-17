// ============================================================
//  SavedJobController.cs  (CORRECTED)
//  ASP.NET Web API (.NET Framework 4.x)
// ============================================================

using System;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Web.Http;
using JobPortalAPI.Models;
using JobPortalAPI.Data;

namespace JobPortalAPI.Controllers
{
    [RoutePrefix("api/savedjobs")]
    public class SavedJobController : ApiController
    {
        private readonly JobPortalDbContext _context = new JobPortalDbContext();

        // ────────────────────────────────────────────────────
        // POST api/savedjobs/save
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("save")]
        [Authorize(Roles = "User")]
        public IHttpActionResult SaveJob([FromBody] SavedJobDto dto)
        {
            try
            {
                // ✅ UserId from JWT — never from body
                var identity = User.Identity as ClaimsIdentity;
                int userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                bool exists = _context.SavedJobs
                    .Any(s => s.UserId == userId && s.JobId == dto.JobId);

                if (exists)
                    return BadRequest("Job already saved.");

                _context.SavedJobs.Add(new SavedJob
                {
                    UserId = userId,
                    JobId = dto.JobId,
                    SavedDate = DateTime.Now
                });

                _context.SaveChanges();
                return Ok(new { message = "Job saved successfully." });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // GET api/savedjobs/user
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("user")]
        [Authorize(Roles = "User")]
        public IHttpActionResult GetSavedJobs()
        {
            try
            {
                var identity = User.Identity as ClaimsIdentity;
                int userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                var jobs = _context.SavedJobs
                    .Where(s => s.UserId == userId)
                    .Select(s => new
                    {
                        s.SavedJobId,
                        s.JobId,
                        JobTitle = s.Job.Title,
                        Location = s.Job.Location,
                        Category = s.Job.Category,
                        JobType = s.Job.JobType,
                        Salary = s.Job.Salary,
                        Skills = s.Job.Skills,
                        s.SavedDate
                    })
                    .ToList();

                return Ok(jobs);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // GET api/savedjobs/check/{jobId}
        // Angular uses this to show "Saved ✓" button state
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("check/{jobId:int}")]
        [Authorize(Roles = "User")]
        public IHttpActionResult IsJobSaved(int jobId)
        {
            try
            {
                var identity = User.Identity as ClaimsIdentity;
                int userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                bool isSaved = _context.SavedJobs
                    .Any(s => s.UserId == userId && s.JobId == jobId);

                return Ok(new { isSaved = isSaved });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // DELETE api/savedjobs/{id}
        // ────────────────────────────────────────────────────
        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "User")]
        public IHttpActionResult DeleteSavedJob(int id)
        {
            try
            {
                var saved = _context.SavedJobs.Find(id);
                if (saved == null)
                    return NotFound();

                // ✅ Security: only owner can delete
                var identity = User.Identity as ClaimsIdentity;
                int userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                if (saved.UserId != userId)
                    return StatusCode(HttpStatusCode.Forbidden);

                _context.SavedJobs.Remove(saved);
                _context.SaveChanges();

                return Ok(new { message = "Removed from saved jobs." });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }

    // ── Saved Job DTO ─────────────────────────────────────────
    public class SavedJobDto
    {
        public int JobId { get; set; }
    }
}
