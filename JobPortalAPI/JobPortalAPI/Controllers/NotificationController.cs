// ============================================================
//  NotificationController.cs
//  ASP.NET Web API (.NET Framework 4.x)
// ============================================================

namespace JobPortalAPI.Controllers
{
    using System;
    using System.Linq;
    using System.Security.Claims;
    using System.Web.Http;
    using JobPortalAPI.Models;
    using JobPortalAPI.Data;

    [RoutePrefix("api/notification")]
    public class NotificationController : ApiController
    {
        private readonly JobPortalDbContext _context = new JobPortalDbContext();

        // ────────────────────────────────────────────────────
        // GET api/notification
        // Get all notifications for logged-in user
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("")]
        [Authorize]
        public IHttpActionResult GetNotifications()
        {
            try
            {
                var identity = User.Identity as ClaimsIdentity;
                int userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                var notifs = _context.Notifications
                    .Where(n => n.UserId == userId)
                    .OrderByDescending(n => n.CreatedDate)
                    .Select(n => new
                    {
                        n.NotifId,
                        n.Message,
                        n.IsRead,
                        n.Type,
                        n.CreatedDate
                    })
                    .ToList();

                return Ok(notifs);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // GET api/notification/unread-count
        // Returns count of unread notifications (for navbar badge)
        // ────────────────────────────────────────────────────
        [HttpGet]
        [Route("unread-count")]
        [Authorize]
        public IHttpActionResult GetUnreadCount()
        {
            try
            {
                var identity = User.Identity as ClaimsIdentity;
                int userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                int count = _context.Notifications
                    .Count(n => n.UserId == userId && !n.IsRead);

                return Ok(new { count = count });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // POST api/notification/mark-read/{id}
        // Mark single notification as read
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("mark-read/{id:int}")]
        [Authorize]
        public IHttpActionResult MarkRead(int id)
        {
            try
            {
                var notif = _context.Notifications.Find(id);
                if (notif == null)
                    return NotFound();

                notif.IsRead = true;
                _context.SaveChanges();

                return Ok(new { message = "Marked as read." });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // POST api/notification/mark-all-read
        // Mark ALL notifications as read
        // ────────────────────────────────────────────────────
        [HttpPost]
        [Route("mark-all-read")]
        [Authorize]
        public IHttpActionResult MarkAllRead()
        {
            try
            {
                var identity = User.Identity as ClaimsIdentity;
                int userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                var unread = _context.Notifications
                    .Where(n => n.UserId == userId && !n.IsRead)
                    .ToList();

                unread.ForEach(n => n.IsRead = true);
                _context.SaveChanges();

                return Ok(new { message = unread.Count + " notifications marked as read." });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // ────────────────────────────────────────────────────
        // DELETE api/notification/clear
        // Clear ALL notifications for user
        // ────────────────────────────────────────────────────
        [HttpDelete]
        [Route("clear")]
        [Authorize]
        public IHttpActionResult ClearAll()
        {
            try
            {
                var identity = User.Identity as ClaimsIdentity;
                int userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                var notifs = _context.Notifications
                    .Where(n => n.UserId == userId)
                    .ToList();

                _context.Notifications.RemoveRange(notifs);
                _context.SaveChanges();

                return Ok(new { message = "All notifications cleared." });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

