// ============================================================
//  Controllers/ProfileController.cs
//  ASP.NET Web API (.NET Framework 4.x)
// ============================================================

using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using JobPortalAPI.Data;
using JobPortalAPI.Models;

namespace JobPortalAPI.Controllers
{
    [RoutePrefix("api/profile")]
    [EnableCors(origins: "http://localhost:4200", headers: "*", methods: "*")]
    public class ProfileController : ApiController
    {
        private readonly JobPortalDbContext _context = new JobPortalDbContext();

        // ── Helper: get userId from JWT ──────────────────────
        private int GetUserId()
        {
            var identity = User.Identity as ClaimsIdentity;
            return int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        // ────────────────────────────────────────────────────
        // GET api/profile/me
        // Get logged-in user's full profile
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("me")]
        [Authorize]
        public IHttpActionResult GetMyProfile()
        {
            try
            {
                int userId = GetUserId();
                return Ok(BuildProfileResponse(userId));
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // ────────────────────────────────────────────────────
        // GET api/profile/{userId}
        // Admin views any user's profile
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("{userId:int}")]
        [Authorize]
        public IHttpActionResult GetProfile(int userId)
        {
            try
            {
                var user = _context.Users.Find(userId);
                if (user == null) return NotFound();
                return Ok(BuildProfileResponse(userId));
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // ── Build full profile response ──────────────────────
        private object BuildProfileResponse(int userId)
        {
            var user = _context.Users.Find(userId);

            var education = _context.UserEducations
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.StartYear)
                .Select(e => new {
                    e.EducationId,
                    e.Degree,
                    e.College,
                    e.StartYear,
                    e.EndYear,
                    e.IsCurrently,
                    e.Grade
                }).ToList();

            var experience = _context.UserExperiences
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.StartDate)
                .Select(e => new {
                    e.ExperienceId,
                    e.Company,
                    e.Role,
                    e.StartDate,
                    e.EndDate,
                    e.IsCurrently,
                    e.Description
                }).ToList();

            var projects = _context.UserProjects
                .Where(p => p.UserId == userId)
                .Select(p => new {
                    p.ProjectId,
                    p.Title,
                    p.Description,
                    p.TechStack,
                    p.ProjectUrl,
                    p.GitHubUrl
                }).ToList();

            return new
            {
                user.UserId,
                user.Name,
                user.Email,
                user.Phone,
                user.ProfilePhoto,
                user.Location,
                user.About,
                user.Skills,
                user.ResumeFile,
                user.LinkedInUrl,
                user.GitHubUrl,
                user.CreatedDate,
                Education = education,
                Experience = experience,
                Projects = projects
            };
        }

        // ────────────────────────────────────────────────────
        // PUT api/profile/basic
        // Update basic info + social links
        // ────────────────────────────────────────────────────
        [HttpPut]
        [Route("basic")]
        [Authorize]
        public IHttpActionResult UpdateBasic([FromBody] BasicInfoDto dto)
        {
            try
            {
                int userId = GetUserId();
                var user = _context.Users.Find(userId);
                if (user == null) return NotFound();

                user.Name = dto.Name ?? user.Name;
                user.Phone = dto.Phone ?? user.Phone;
                user.Location = dto.Location ?? user.Location;
                user.About = dto.About ?? user.About;
                user.Skills = dto.Skills ?? user.Skills;
                user.LinkedInUrl = dto.LinkedInUrl ?? user.LinkedInUrl;
                user.GitHubUrl = dto.GitHubUrl ?? user.GitHubUrl;
                user.UpdatedDate = DateTime.Now;

                _context.SaveChanges();
                return Ok(new { message = "Profile updated successfully." });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // ────────────────────────────────────────────────────
        // POST api/profile/upload-photo
        // Upload profile photo
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("upload-photo")]
        [Authorize]
        public async Task<IHttpActionResult> UploadPhoto()
        {
            try
            {
                if (!Request.Content.IsMimeMultipartContent())
                    return BadRequest("Please upload a file.");

                string folder = System.Web.Hosting.HostingEnvironment
                    .MapPath("~/ProfilePhotos/");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var provider = new MultipartFormDataStreamProvider(folder);
                await Request.Content.ReadAsMultipartAsync(provider);

                foreach (var file in provider.FileData)
                {
                    string ext = Path.GetExtension(
                        file.Headers.ContentDisposition.FileName.Trim('"'));
                    string newName = Guid.NewGuid() + ext;
                    string newPath = Path.Combine(folder, newName);
                    File.Move(file.LocalFileName, newPath);

                    int userId = GetUserId();
                    var user = _context.Users.Find(userId);
                    user.ProfilePhoto = "/ProfilePhotos/" + newName;
                    user.UpdatedDate = DateTime.Now;
                    _context.SaveChanges();

                    return Ok(new { photoUrl = user.ProfilePhoto });
                }
                return BadRequest("No file received.");
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // ────────────────────────────────────────────────────
        // POST api/profile/upload-resume
        // Upload resume PDF
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("upload-resume")]
        [Authorize]
        public async Task<IHttpActionResult> UploadResume()
        {
            try
            {
                if (!Request.Content.IsMimeMultipartContent())
                    return BadRequest("Please upload a file.");

                string folder = System.Web.Hosting.HostingEnvironment
                    .MapPath("~/Resumes/");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var provider = new MultipartFormDataStreamProvider(folder);
                await Request.Content.ReadAsMultipartAsync(provider);

                foreach (var file in provider.FileData)
                {
                    string ext = Path.GetExtension(
                        file.Headers.ContentDisposition.FileName.Trim('"'));
                    string newName = Guid.NewGuid() + ext;
                    string newPath = Path.Combine(folder, newName);
                    File.Move(file.LocalFileName, newPath);

                    int userId = GetUserId();
                    var user = _context.Users.Find(userId);
                    user.ResumeFile = "/Resumes/" + newName;
                    user.UpdatedDate = DateTime.Now;
                    _context.SaveChanges();

                    return Ok(new { resumeUrl = user.ResumeFile });
                }
                return BadRequest("No file received.");
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // ────────────────────────────────────────────────────
        // Education CRUD
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("education")]
        [Authorize]
        public IHttpActionResult AddEducation([FromBody] EducationDto dto)
        {
            try
            {
                int userId = GetUserId();
                var edu = new UserEducation
                {
                    UserId = userId,
                    Degree = dto.Degree,
                    College = dto.College,
                    StartYear = dto.StartYear,
                    EndYear = dto.EndYear,
                    IsCurrently = dto.IsCurrently,
                    Grade = dto.Grade
                };
                _context.UserEducations.Add(edu);
                _context.SaveChanges();
                return Ok(new { message = "Education added.", edu.EducationId });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        [HttpPut]
        [Route("education/{id:int}")]
        [Authorize]
        public IHttpActionResult UpdateEducation(int id, [FromBody] EducationDto dto)
        {
            try
            {
                int userId = GetUserId();
                var edu = _context.UserEducations
                    .FirstOrDefault(e => e.EducationId == id && e.UserId == userId);
                if (edu == null) return NotFound();

                edu.Degree = dto.Degree;
                edu.College = dto.College;
                edu.StartYear = dto.StartYear;
                edu.EndYear = dto.EndYear;
                edu.IsCurrently = dto.IsCurrently;
                edu.Grade = dto.Grade;
                _context.SaveChanges();
                return Ok(new { message = "Education updated." });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        [HttpDelete]
        [Route("education/{id:int}")]
        [Authorize]
        public IHttpActionResult DeleteEducation(int id)
        {
            try
            {
                int userId = GetUserId();
                var edu = _context.UserEducations
                    .FirstOrDefault(e => e.EducationId == id && e.UserId == userId);
                if (edu == null) return NotFound();
                _context.UserEducations.Remove(edu);
                _context.SaveChanges();
                return Ok(new { message = "Education removed." });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // ────────────────────────────────────────────────────
        // Experience CRUD
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("experience")]
        [Authorize]
        public IHttpActionResult AddExperience([FromBody] ExperienceDto dto)
        {
            try
            {
                int userId = GetUserId();
                var exp = new UserExperience
                {
                    UserId = userId,
                    Company = dto.Company,
                    Role = dto.Role,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    IsCurrently = dto.IsCurrently,
                    Description = dto.Description
                };
                _context.UserExperiences.Add(exp);
                _context.SaveChanges();
                return Ok(new { message = "Experience added.", exp.ExperienceId });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        [HttpPut]
        [Route("experience/{id:int}")]
        [Authorize]
        public IHttpActionResult UpdateExperience(int id, [FromBody] ExperienceDto dto)
        {
            try
            {
                int userId = GetUserId();
                var exp = _context.UserExperiences
                    .FirstOrDefault(e => e.ExperienceId == id && e.UserId == userId);
                if (exp == null) return NotFound();

                exp.Company = dto.Company;
                exp.Role = dto.Role;
                exp.StartDate = dto.StartDate;
                exp.EndDate = dto.EndDate;
                exp.IsCurrently = dto.IsCurrently;
                exp.Description = dto.Description;
                _context.SaveChanges();
                return Ok(new { message = "Experience updated." });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        [HttpDelete]
        [Route("experience/{id:int}")]
        [Authorize]
        public IHttpActionResult DeleteExperience(int id)
        {
            try
            {
                int userId = GetUserId();
                var exp = _context.UserExperiences
                    .FirstOrDefault(e => e.ExperienceId == id && e.UserId == userId);
                if (exp == null) return NotFound();
                _context.UserExperiences.Remove(exp);
                _context.SaveChanges();
                return Ok(new { message = "Experience removed." });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // ────────────────────────────────────────────────────
        // Projects CRUD
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("project")]
        [Authorize]
        public IHttpActionResult AddProject([FromBody] ProjectDto dto)
        {
            try
            {
                int userId = GetUserId();
                var proj = new UserProject
                {
                    UserId = userId,
                    Title = dto.Title,
                    Description = dto.Description,
                    TechStack = dto.TechStack,
                    ProjectUrl = dto.ProjectUrl,
                    GitHubUrl = dto.GitHubUrl
                };
                _context.UserProjects.Add(proj);
                _context.SaveChanges();
                return Ok(new { message = "Project added.", proj.ProjectId });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        [HttpPut]
        [Route("project/{id:int}")]
        [Authorize]
        public IHttpActionResult UpdateProject(int id, [FromBody] ProjectDto dto)
        {
            try
            {
                int userId = GetUserId();
                var proj = _context.UserProjects
                    .FirstOrDefault(p => p.ProjectId == id && p.UserId == userId);
                if (proj == null) return NotFound();

                proj.Title = dto.Title;
                proj.Description = dto.Description;
                proj.TechStack = dto.TechStack;
                proj.ProjectUrl = dto.ProjectUrl;
                proj.GitHubUrl = dto.GitHubUrl;
                _context.SaveChanges();
                return Ok(new { message = "Project updated." });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        [HttpDelete]
        [Route("project/{id:int}")]
        [Authorize]
        public IHttpActionResult DeleteProject(int id)
        {
            try
            {
                int userId = GetUserId();
                var proj = _context.UserProjects
                    .FirstOrDefault(p => p.ProjectId == id && p.UserId == userId);
                if (proj == null) return NotFound();
                _context.UserProjects.Remove(proj);
                _context.SaveChanges();
                return Ok(new { message = "Project removed." });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }
    }

    // ── DTOs ──────────────────────────────────────────────────
    public class BasicInfoDto
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Location { get; set; }
        public string About { get; set; }
        public string Skills { get; set; }
        public string LinkedInUrl { get; set; }
        public string GitHubUrl { get; set; }
    }

    public class EducationDto
    {
        public string Degree { get; set; }
        public string College { get; set; }
        public int StartYear { get; set; }
        public int? EndYear { get; set; }
        public bool IsCurrently { get; set; }
        public string Grade { get; set; }
    }

    public class ExperienceDto
    {
        public string Company { get; set; }
        public string Role { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrently { get; set; }
        public string Description { get; set; }
    }

    public class ProjectDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string TechStack { get; set; }
        public string ProjectUrl { get; set; }
        public string GitHubUrl { get; set; }
    }
}