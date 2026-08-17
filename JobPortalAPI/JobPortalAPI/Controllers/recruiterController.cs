// ============================================================
//  Controllers/RecruiterController.cs
// ============================================================
using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Cors;
using JobPortalAPI.Data;
using JobPortalAPI.Models;
using System.Net.Http;
using System.Net.Http.Headers;

namespace JobPortalAPI.Controllers
{
    [RoutePrefix("api/recruiter")]
    [EnableCors(origins: "http://localhost:4200", headers: "*", methods: "*")]
    public class RecruiterController : ApiController
    {
        private readonly JobPortalDbContext _context = new JobPortalDbContext();

        private int GetUserId()
        {
            var identity = User.Identity as ClaimsIdentity;
            return int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        // ────────────────────────────────────────────────────
        // GET api/recruiter
        // Get recruiter profile (public — shown on job detail)
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("")]
        [AllowAnonymous]
        public IHttpActionResult GetRecruiterProfile()
        {
            try
            {
                var profile = _context.RecruiterProfiles
                    .OrderByDescending(r => r.CreatedDate)
                    .Select(r => new
                    {
                        r.RecruiterProfileId,
                        r.CompanyName,
                        r.CompanyDescription,
                        r.CompanyLogo,
                        r.Website,
                        r.Industry,
                        r.Location
                    })
                    .FirstOrDefault();

                if (profile == null)
                    return Ok(new { exists = false });

                return Ok(new { exists = true, profile });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // ────────────────────────────────────────────────────
        // POST api/recruiter
        // Create or update recruiter profile (Admin only)
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("")]
        [Authorize(Roles = "Admin")]
        public IHttpActionResult SaveProfile([FromBody] RecruiterProfileDto dto)
        {
            try
            {
                int userId = GetUserId();
                var existing = _context.RecruiterProfiles
                    .FirstOrDefault(r => r.UserId == userId);

                if (existing != null)
                {
                    existing.CompanyName = dto.CompanyName;
                    existing.CompanyDescription = dto.CompanyDescription;
                    existing.Website = dto.Website;
                    existing.Industry = dto.Industry;
                    existing.Location = dto.Location;
                    existing.UpdatedDate = DateTime.Now;
                }
                else
                {
                    _context.RecruiterProfiles.Add(new RecruiterProfile
                    {
                        UserId = userId,
                        CompanyName = dto.CompanyName,
                        CompanyDescription = dto.CompanyDescription,
                        Website = dto.Website,
                        Industry = dto.Industry,
                        Location = dto.Location,
                        CreatedDate = DateTime.Now
                    });
                }

                _context.SaveChanges();
                return Ok(new { message = "Recruiter profile saved." });
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }

        // ────────────────────────────────────────────────────
        // POST api/recruiter/upload-logo
        // Upload company logo (Admin only)
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("upload-logo")]
        [Authorize(Roles = "Admin")]
        public async Task<IHttpActionResult> UploadLogo()
        {
            try
            {
                if (!Request.Content.IsMimeMultipartContent())
                    return BadRequest("Please upload a file.");

                string folder = System.Web.Hosting.HostingEnvironment
                    .MapPath("~/CompanyLogos/");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var provider = new System.Net.Http.MultipartFormDataStreamProvider(folder);
                await Request.Content.ReadAsMultipartAsync(provider);

                foreach (var file in provider.FileData)
                {
                    string ext = Path.GetExtension(
                        file.Headers.ContentDisposition.FileName.Trim('"'));
                    string newName = Guid.NewGuid() + ext;
                    string newPath = Path.Combine(folder, newName);
                    File.Move(file.LocalFileName, newPath);

                    int userId = GetUserId();
                    var profile = _context.RecruiterProfiles
                        .FirstOrDefault(r => r.UserId == userId);

                    if (profile == null)
                    {
                        profile = new RecruiterProfile
                        {
                            UserId = userId,
                            CompanyName = "HireHub",
                            CreatedDate = DateTime.Now
                        };
                        _context.RecruiterProfiles.Add(profile);
                    }

                    profile.CompanyLogo = "/CompanyLogos/" + newName;
                    profile.UpdatedDate = DateTime.Now;
                    _context.SaveChanges();

                    return Ok(new { logoUrl = profile.CompanyLogo });
                }

                return BadRequest("No file received.");
            }
            catch (Exception ex) { return InternalServerError(ex); }
        }
    }

    public class RecruiterProfileDto
    {
        public string CompanyName { get; set; }
        public string CompanyDescription { get; set; }
        public string Website { get; set; }
        public string Industry { get; set; }
        public string Location { get; set; }
    }
}