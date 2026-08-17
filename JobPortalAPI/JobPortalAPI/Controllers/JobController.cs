// ============================================================
//  JobController.cs
//  ASP.NET Web API (.NET Framework 4.x)
// ============================================================

using System;
using System.Linq;
using System.Security.Claims;
using System.Web.Http;
using JobPortalAPI.Models;
using JobPortalAPI.Data;
using JobPortalAPI.Enums;

namespace JobPortalAPI.Controllers
{
    [RoutePrefix("api/job")]
    public class JobController : ApiController
    {
        private readonly JobPortalDbContext _context = new JobPortalDbContext();

        // ────────────────────────────────────────────────────
        // GET api/job  —  All active jobs (Public)
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("")]
        [AllowAnonymous]
        public IHttpActionResult GetAllJobs()
        {
            try
            {
                var jobs = _context.Jobs
                    .Where(j => j.IsActive)
                    .OrderByDescending(j => j.CreatedDate)
                    .Select(j => new
                    {
                        j.JobId,
                        j.Title,
                        j.Description,
                        j.Location,
                        j.Salary,
                        j.Category,
                        j.JobType,
                        j.Experience,
                        j.Skills,
                        j.IsActive,
                        j.Deadline,
                        j.CreatedDate,
                        PostedByName = j.PostedByUser.Name  // Navigation property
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
        // GET api/job/{id}  —  Single job detail (Public)
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("{id:int}")]
        [AllowAnonymous]
        public IHttpActionResult GetJobById(int id)
        {
            try
            {
                var job = _context.Jobs
                    .Where(j => j.JobId == id && j.IsActive)
                    .Select(j => new
                    {
                        j.JobId,
                        j.Title,
                        j.Description,
                        j.Location,
                        j.Salary,
                        j.Category,
                        j.JobType,
                        j.Experience,
                        j.Skills,
                        j.Deadline,
                        j.CreatedDate,
                        PostedByName = j.PostedByUser.Name
                    })
                    .FirstOrDefault();

                if (job == null)
                    return NotFound();

                return Ok(job);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // GET api/job/search?keyword=&location=&category=
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("search")]
        [AllowAnonymous]
        public IHttpActionResult SearchJobs(
            string keyword = "",
            string location = "",
            string category = "")
        {
            try
            {
                var query = _context.Jobs.Where(j => j.IsActive);

                if (!string.IsNullOrWhiteSpace(keyword))
                    query = query.Where(j =>
                        j.Title.Contains(keyword) ||
                        (j.Skills != null && j.Skills.Contains(keyword)));

                if (!string.IsNullOrWhiteSpace(location))
                    query = query.Where(j => j.Location.Contains(location));

                if (!string.IsNullOrWhiteSpace(category))
                    query = query.Where(j => j.Category.Contains(category));

                var result = query
                    .OrderByDescending(j => j.CreatedDate)
                    .Select(j => new
                    {
                        j.JobId,
                        j.Title,
                        j.Location,
                        j.Salary,
                        j.Category,
                        j.JobType,
                        j.Skills,
                        j.CreatedDate
                    })
                    .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // GET api/job/admin/all  —  All jobs including inactive (Admin)
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("admin/all")]
        [Authorize(Roles = "Admin")]
        public IHttpActionResult GetAllJobsAdmin()
        {
            try
            {
                var jobs = _context.Jobs
                    .OrderByDescending(j => j.CreatedDate)
                    .Select(j => new
                    {
                        j.JobId,
                        j.Title,
                        j.Location,
                        j.Category,
                        j.JobType,
                        j.Salary,
                        j.IsActive,
                        j.CreatedDate,
                        TotalApplicants = j.Applications.Count()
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
        // GET api/job/{id}/applicants  —  View applicants (Admin)
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("{id:int}/applicants")]
        [Authorize(Roles = "Admin")]
        public IHttpActionResult GetApplicants(int id)
        {
            try
            {
                var applicants = _context.Applications
                    .Where(a => a.JobId == id)
                    .Select(a => new
                    {
                        a.ApplicationId,
                        a.UserId,
                        Name = a.User.Name,
                        Email = a.User.Email,
                        Phone = a.User.Phone,
                        a.ResumePath,
                        a.CoverLetter,
                        a.Status,
                        a.AppliedDate,
                        a.UpdatedDate
                    })
                    .ToList();

                return Ok(applicants);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // POST api/job  —  Add new job (Admin only)
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("")]
        [Authorize(Roles = "Admin")]
        public IHttpActionResult AddJob([FromBody] JobDto dto)
        {
            try
            {
                if (dto == null
                    || string.IsNullOrWhiteSpace(dto.Title)
                    || string.IsNullOrWhiteSpace(dto.Location))
                    return BadRequest("Title and Location are required.");

                // Get AdminId from JWT token
                var identity = User.Identity as ClaimsIdentity;
                int adminId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                var job = new Job
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    Location = dto.Location,
                    Salary = dto.Salary,
                    Category = dto.Category,
                    JobType = string.IsNullOrEmpty(dto.JobType) ? "Full-Time" : dto.JobType,
                    Experience = dto.Experience,
                    Skills = dto.Skills,
                    Deadline = dto.Deadline,
                    PostedBy = adminId,   // ✅ From JWT — not from body
                    IsActive = true,
                    CreatedDate = DateTime.Now,  // ✅ Explicitly set
                    //UpdatedDate = DateTime.Now
                };

                _context.Jobs.Add(job);
                _context.SaveChanges();

                return Ok(new { message = "Job posted successfully", jobId = job.JobId });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // PUT api/job/{id}  —  Update job (Admin only)
        // ────────────────────────────────────────────────────
        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IHttpActionResult UpdateJob(int id, [FromBody] JobDto dto)
        {
            try
            {
                var job = _context.Jobs.Find(id);
                if (job == null)
                    return NotFound();

                // ✅ Ownership check — only the posting admin can edit
                var identity = User.Identity as ClaimsIdentity;
                int adminId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                if (job.PostedBy != adminId)
                    return StatusCode(System.Net.HttpStatusCode.Forbidden);

                job.Title = dto.Title;
                job.Description = dto.Description;
                job.Location = dto.Location;
                job.Salary = dto.Salary;
                job.Category = dto.Category;
                job.JobType = dto.JobType;
                job.Experience = dto.Experience;
                job.Skills = dto.Skills;
                job.Deadline = dto.Deadline;

                _context.SaveChanges();

                return Ok(new { message = "Job updated successfully" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // DELETE api/job/{id}  —  Soft delete (Admin only)
        // ────────────────────────────────────────────────────
        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IHttpActionResult DeleteJob(int id)
        {
            try
            {
                var job = _context.Jobs.Find(id);
                if (job == null)
                    return NotFound();

                // ✅ Soft delete — data not lost
                job.IsActive = false;
                _context.SaveChanges();

                return Ok(new { message = "Job deleted successfully" });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // GET api/job/stats  —  Dashboard stats (Admin only)
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("stats")]
        [Authorize(Roles = "Admin")]
        public IHttpActionResult GetStats()
        {
            try
            {
                int totalJobs = _context.Jobs.Count(j => j.IsActive);
                int totalUsers = _context.Users.Count(u => u.Role == "User" && u.IsActive);
                int totalApplications = _context.Applications.Count();
                int totalHired = _context.Applications.Count(a => a.Status == "Hired");

                return Ok(new
                {
                    totalJobs,
                    totalUsers,
                    totalApplications,
                    totalHired
                });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }
    }

    // ── Job DTO ───────────────────────────────────────────────
    public class JobDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public decimal? Salary { get; set; }
        public string Category { get; set; }
        public string JobType { get; set; }
        public string Experience { get; set; }
        public string Skills { get; set; }
        public DateTime? Deadline { get; set; }
    }
}
