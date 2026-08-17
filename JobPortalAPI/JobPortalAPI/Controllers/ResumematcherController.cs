// ============================================================
//  ResumeMatcherController.cs
//  AI Resume Matcher Feature
//  ASP.NET Web Application (.NET Framework)
//  
//  NuGet Required:
//    Install-Package iTextSharp          ← PDF text extract
//    Install-Package DocumentFormat.OpenXml ← DOCX text extract
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Http;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using JobPortalAPI.Data;
using JobPortalAPI.Models;

namespace JobPortalAPI.Controllers
{
    [RoutePrefix("api/matcher")]
    public class ResumeMatcherController : ApiController
    {
        private readonly JobPortalDbContext _context = new JobPortalDbContext();

        // ─────────────────────────────────────────────────────
        // POST api/matcher/analyze
        // Match resume with a specific job
        // ─────────────────────────────────────────────────────
        [HttpPost]
        [Route("analyze")]
        [Authorize]
        public IHttpActionResult AnalyzeResume([FromBody] MatchRequestDto dto)
        {
            try
            {
                if (dto == null || dto.JobId == 0 || string.IsNullOrWhiteSpace(dto.ResumePath))
                    return BadRequest("JobId and ResumePath are required.");

                // 1. Get job details
                var job = _context.Jobs.Find(dto.JobId);
                if (job == null)
                    return NotFound();

                // 2. Extract text from resume file
                string resumeText = ExtractTextFromFile(dto.ResumePath);

                if (string.IsNullOrWhiteSpace(resumeText))
                    return BadRequest("Could not read resume file. Please upload PDF or DOCX.");

                // 3. Get job skills list
                var jobSkills = ParseSkills(job.Skills ?? "");
                string jobDescription = (job.Description ?? "") + " " + (job.Skills ?? "");

                // 4. Run matching algorithm
                var result = CalculateMatch(resumeText, jobSkills, jobDescription, job);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ─────────────────────────────────────────────────────
        // POST api/matcher/analyze-text
        // Match manually entered skills text with a job
        // (No file needed — for quick test)
        // ─────────────────────────────────────────────────────
        [HttpPost]
        [Route("analyze-text")]
        [Authorize]
        public IHttpActionResult AnalyzeText([FromBody] TextMatchRequestDto dto)
        {
            try
            {
                if (dto == null || dto.JobId == 0 || string.IsNullOrWhiteSpace(dto.ResumeText))
                    return BadRequest("JobId and ResumeText are required.");

                var job = _context.Jobs.Find(dto.JobId);
                if (job == null) return NotFound();

                var jobSkills = ParseSkills(job.Skills ?? "");
                string jobDescription = (job.Description ?? "") + " " + (job.Skills ?? "");

                var result = CalculateMatch(dto.ResumeText, jobSkills, jobDescription, job);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ─────────────────────────────────────────────────────
        // POST api/matcher/bulk-match/{jobId}
        // Admin: Rank ALL applicants for a job by match score
        // ─────────────────────────────────────────────────────
        [HttpGet]
        [Route("bulk-match/{jobId:int}")]
        [Authorize]
        public IHttpActionResult BulkMatch(int jobId)
        {
            try
            {
                var job = _context.Jobs.Find(jobId);
                if (job == null) return NotFound();

                var applications = _context.Applications
                    .Where(a => a.JobId == jobId)
                    .ToList();

                var jobSkills = ParseSkills(job.Skills ?? "");
                string jobDesc = (job.Description ?? "") + " " + (job.Skills ?? "");

                var results = new List<object>();

                foreach (var app in applications)
                {
                    try
                    {
                        string resumeText = ExtractTextFromFile(app.ResumePath);
                        var match = CalculateMatch(resumeText, jobSkills, jobDesc, job);
                        var user = _context.Users.Find(app.UserId);

                        results.Add(new
                        {
                            applicationId = app.ApplicationId,
                            userName = user?.Name ?? "Unknown",
                            userEmail = user?.Email ?? "",
                            matchPercent = match.MatchPercent,
                            matchedSkills = match.MatchedSkills,
                            missingSkills = match.MissingSkills,
                            grade = match.Grade,
                            resumePath = app.ResumePath,
                            status = app.Status
                        });
                    }
                    catch
                    {
                        // Skip if resume can't be read
                    }
                }

                // Sort by match % descending
                var sorted = results
                    .OrderByDescending(r => ((dynamic)r).matchPercent)
                    .ToList();

                return Ok(new
                {
                    jobTitle = job.Title,
                    totalApplicants = results.Count,
                    rankedApplicants = sorted
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ═══════════════════════════════════════════════════
        // CORE MATCHING ALGORITHM
        // ═══════════════════════════════════════════════════
        private MatchResultDto CalculateMatch(
            string resumeText,
            List<string> jobSkills,
            string jobDescription,
            Job job)
        {
            // Normalize text
            string resumeLower = resumeText.ToLower();

            // ── 1. SKILL MATCHING (60% weight) ──────────────
            var matchedSkills = new List<string>();
            var missingSkills = new List<string>();

            foreach (var skill in jobSkills)
            {
                string skillLower = skill.ToLower().Trim();
                // Check various forms (e.g. "C#" also matches "csharp")
                bool found = resumeLower.Contains(skillLower)
                          || resumeLower.Contains(GetAlias(skillLower));
                if (found)
                    matchedSkills.Add(skill.Trim());
                else
                    missingSkills.Add(skill.Trim());
            }

            double skillScore = jobSkills.Count > 0
                ? (double)matchedSkills.Count / jobSkills.Count * 100
                : 0;

            // ── 2. EXPERIENCE MATCHING (20% weight) ─────────
            double expScore = 0;
            string expRequired = job.Experience ?? "";
            int requiredYears = ExtractYears(expRequired);
            int resumeYears = ExtractResumeExperience(resumeLower);

            if (requiredYears == 0)
                expScore = 100; // No experience required
            else if (resumeYears >= requiredYears)
                expScore = 100;
            else if (resumeYears > 0)
                expScore = (double)resumeYears / requiredYears * 100;

            // ── 3. KEYWORD MATCHING (20% weight) ────────────
            var jobKeywords = ExtractKeywords(jobDescription);
            var resumeKeywords = ExtractKeywords(resumeText);
            int kwMatches = jobKeywords.Count(k => resumeKeywords.Contains(k));
            double kwScore = jobKeywords.Count > 0
                ? (double)kwMatches / jobKeywords.Count * 100
                : 0;

            // ── FINAL WEIGHTED SCORE ─────────────────────────
            double finalScore = (skillScore * 0.60)
                              + (expScore * 0.20)
                              + (kwScore * 0.20);

            int matchPercent = (int)Math.Round(Math.Min(finalScore, 100));

            // ── GRADE ─────────────────────────────────────────
            string grade = GetGrade(matchPercent);
            string gradeColor = GetGradeColor(matchPercent);
            string suggestion = GetSuggestion(matchPercent, missingSkills);

            // ── RESUME SECTIONS FOUND ─────────────────────────
            var sectionsFound = DetectSections(resumeLower);

            return new MatchResultDto
            {
                MatchPercent = matchPercent,
                SkillScore = (int)Math.Round(skillScore),
                ExperienceScore = (int)Math.Round(expScore),
                KeywordScore = (int)Math.Round(kwScore),
                MatchedSkills = matchedSkills,
                MissingSkills = missingSkills,
                Grade = grade,
                GradeColor = gradeColor,
                Suggestion = suggestion,
                SectionsFound = sectionsFound,
                TotalJobSkills = jobSkills.Count,
                MatchedCount = matchedSkills.Count,
                ResumeYearsExp = resumeYears,
                RequiredYearsExp = requiredYears
            };
        }

        // ═══════════════════════════════════════════════════
        // FILE TEXT EXTRACTION
        // ═══════════════════════════════════════════════════
        private string ExtractTextFromFile(string resumePath)
        {
            string fullPath = HttpContext.Current.Server.MapPath("~" + resumePath);

            if (!File.Exists(fullPath))
                return "";

            string ext = System.IO.Path.GetExtension(fullPath).ToLower();

            if (ext == ".pdf")
                return ExtractTextFromPdf(fullPath);
            else if (ext == ".docx")
                return ExtractTextFromDocx(fullPath);
            else if (ext == ".txt")
                return File.ReadAllText(fullPath);

            return "";
        }

        private string ExtractTextFromPdf(string path)
        {
            var sb = new StringBuilder();
            try
            {
                using (var reader = new PdfReader(path))
                {
                    for (int i = 1; i <= reader.NumberOfPages; i++)
                    {
                        sb.Append(PdfTextExtractor.GetTextFromPage(reader, i));
                        sb.Append(" ");
                    }
                }
            }
            catch { }
            return sb.ToString();
        }

        private string ExtractTextFromDocx(string path)
        {
            var sb = new StringBuilder();
            try
            {
                using (var doc = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(path, false))
                {
                    var body = doc.MainDocumentPart.Document.Body;
                    foreach (var para in body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
                    {
                        sb.Append(para.InnerText + " ");
                    }
                }
            }
            catch { }
            return sb.ToString();
        }

        // ═══════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════
        private List<string> ParseSkills(string skills)
        {
            if (string.IsNullOrWhiteSpace(skills))
                return new List<string>();

            return skills.Split(new[] { ',', ';', '\n', '|' }, StringSplitOptions.RemoveEmptyEntries)
                         .Select(s => s.Trim())
                         .Where(s => !string.IsNullOrEmpty(s))
                         .ToList();
        }

        private string GetAlias(string skill)
        {
            var aliases = new Dictionary<string, string>
            {
                { "c#",           "csharp" },
                { "c++",          "cpp" },
                { "js",           "javascript" },
                { "ts",           "typescript" },
                { "asp.net",      "aspnet" },
                { "ms sql",       "sql server" },
                { "mssql",        "sql server" },
                { "node.js",      "nodejs" },
                { "react.js",     "reactjs" },
                { "angular.js",   "angularjs" },
                { "vue.js",       "vuejs" },
                { "machine learning", "ml" },
                { "artificial intelligence", "ai" },
            };
            return aliases.ContainsKey(skill) ? aliases[skill] : skill;
        }

        private int ExtractYears(string experience)
        {
            // Extract number from strings like "2-3 years", "0-1 Year", "5+ years"
            var match = Regex.Match(experience, @"(\d+)");
            return match.Success ? int.Parse(match.Groups[1].Value) : 0;
        }

        private int ExtractResumeExperience(string resumeText)
        {
            // Look for patterns like "3 years experience", "2+ years", etc.
            var patterns = new[]
            {
                @"(\d+)\+?\s*years?\s*(of\s*)?(experience|exp)",
                @"experience\s*:?\s*(\d+)\+?\s*years?",
                @"(\d+)\s*years?\s*(of\s*)?work",
            };

            foreach (var pattern in patterns)
            {
                var match = Regex.Match(resumeText, pattern, RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    // Find first capturing group with a digit
                    for (int i = 1; i < match.Groups.Count; i++)
                    {
                        if (int.TryParse(match.Groups[i].Value, out int years))
                            return years;
                    }
                }
            }
            return 0;
        }

        private HashSet<string> ExtractKeywords(string text)
        {
            // Common tech/job keywords to match
            var techKeywords = new[]
            {
                "angular","react","vue","javascript","typescript","html","css",
                "c#","asp.net","web api","entity framework","sql","mysql","mongodb",
                "java","python","node","express","spring","django","flask",
                "git","docker","kubernetes","azure","aws","linux","agile","scrum",
                "rest","api","microservices","testing","debugging","oop","mvc",
                "machine learning","deep learning","tensorflow","pytorch","pandas","numpy"
            };

            string lower = text.ToLower();
            return new HashSet<string>(techKeywords.Where(k => lower.Contains(k)));
        }

        private List<string> DetectSections(string resumeText)
        {
            var sections = new List<string>();
            var sectionMap = new Dictionary<string, string>
            {
                { "education",        "Education" },
                { "experience",       "Experience" },
                { "skills",           "Skills" },
                { "projects",         "Projects" },
                { "certifications",   "Certifications" },
                { "objective",        "Objective/Summary" },
                { "internship",       "Internship" },
                { "achievements",     "Achievements" },
                { "languages",        "Languages" },
                { "hobbies",          "Hobbies/Interests" },
            };

            foreach (var kvp in sectionMap)
            {
                if (resumeText.Contains(kvp.Key))
                    sections.Add(kvp.Value);
            }

            return sections;
        }

        private string GetGrade(int percent)
        {
            if (percent >= 85) return "Excellent Match";
            if (percent >= 70) return "Good Match";
            if (percent >= 50) return "Average Match";
            if (percent >= 30) return "Weak Match";
            return "Poor Match";
        }

        private string GetGradeColor(int percent)
        {
            if (percent >= 85) return "#51cf66";   // Green
            if (percent >= 70) return "#4f8ef7";   // Blue
            if (percent >= 50) return "#ffd43b";   // Yellow
            if (percent >= 30) return "#ff9f43";   // Orange
            return "#ff6b6b";                       // Red
        }

        private string GetSuggestion(int percent, List<string> missing)
        {
            if (percent >= 85)
                return "Your resume is an excellent match! Apply with confidence.";
            if (percent >= 70)
                return $"Strong match! Consider adding: {string.Join(", ", missing.Take(2))}.";
            if (percent >= 50)
                return $"Decent match. Learn these skills to improve: {string.Join(", ", missing.Take(3))}.";
            if (percent >= 30)
                return $"Weak match. Missing key skills: {string.Join(", ", missing.Take(4))}.";
            return $"Your resume needs significant improvement. Focus on: {string.Join(", ", missing.Take(5))}.";
        }
    }

    // ══════════════════════════════════════════════════════
    // DTOs
    // ══════════════════════════════════════════════════════
    public class MatchRequestDto
    {
        public int JobId { get; set; }
        public string ResumePath { get; set; }  // e.g. /Resumes/file.pdf
    }

    public class TextMatchRequestDto
    {
        public int JobId { get; set; }
        public string ResumeText { get; set; }  // Paste resume text
    }

    public class MatchResultDto
    {
        public int MatchPercent { get; set; }
        public int SkillScore { get; set; }
        public int ExperienceScore { get; set; }
        public int KeywordScore { get; set; }
        public List<string> MatchedSkills { get; set; }
        public List<string> MissingSkills { get; set; }
        public string Grade { get; set; }
        public string GradeColor { get; set; }
        public string Suggestion { get; set; }
        public List<string> SectionsFound { get; set; }
        public int TotalJobSkills { get; set; }
        public int MatchedCount { get; set; }
        public int ResumeYearsExp { get; set; }
        public int RequiredYearsExp { get; set; }
    }
}