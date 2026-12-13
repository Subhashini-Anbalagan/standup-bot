using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StandupBot.Data;
using StandupBot.Models;
using StandupBot.Services;

namespace StandupBot.Controllers
{
    public class ManagerController : Controller
    {
        private readonly AppDbContext _db;
        private readonly EmailService _emailService;

        public ManagerController(AppDbContext db, EmailService emailService)
        {
            _db           = db;
            _emailService = emailService;
        }

        // ─── READ ──────────────────────────────────────────────

        // GET → Manager Dashboard with Search & Filter
        public IActionResult Dashboard(string? searchName, string? filterDate)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == null || role != "Manager")
                return RedirectToAction("Login", "Auth");

            var today = DateTime.Today;

            var allMembers = _db.Users
                .Where(u => u.Role == "Member")
                .ToList();

            // Base query
            var standupQuery = _db.Standups
                .Include(s => s.User)
                .AsQueryable();

            // Filter by date
            if (!string.IsNullOrEmpty(filterDate))
            {
                var parsedDate = DateTime.Parse(filterDate);
                standupQuery = standupQuery
                    .Where(s => s.SubmittedAt.Date == parsedDate.Date);
            }
            else
            {
                standupQuery = standupQuery
                    .Where(s => s.SubmittedAt.Date == today);
            }

            // Search by member name
            if (!string.IsNullOrEmpty(searchName))
            {
                standupQuery = standupQuery
                    .Where(s => s.User!.Name
                    .Contains(searchName));
            }

            var todayStandups = standupQuery
                .OrderByDescending(s => s.SubmittedAt)
                .ToList();

            ViewBag.ManagerName   = HttpContext.Session.GetString("UserName");
            ViewBag.AllMembers    = allMembers;
            ViewBag.TodayStandups = todayStandups;
            ViewBag.TotalMembers  = allMembers.Count;
            ViewBag.Submitted     = todayStandups.Count;
            ViewBag.Pending       = allMembers.Count - todayStandups.Count;
            ViewBag.SearchName    = searchName;
            ViewBag.FilterDate    = filterDate ?? today.ToString("yyyy-MM-dd");

            return View();
        }

        // ─── DELETE ────────────────────────────────────────────

        // GET → Manager Deletes a Standup
        public IActionResult DeleteStandup(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == null || role != "Manager")
                return RedirectToAction("Login", "Auth");

            var standup = _db.Standups
                .FirstOrDefault(s => s.StandupID == id);

            if (standup != null)
            {
                _db.Standups.Remove(standup);
                _db.SaveChanges();
                TempData["Success"] = "Standup deleted successfully!";
            }

            return RedirectToAction("Dashboard");
        }

        // ─── EMAIL REPORT ──────────────────────────────────────

        // POST → Send Email Report
        [HttpPost]
        public IActionResult SendReport()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == null || role != "Manager")
                return RedirectToAction("Login", "Auth");

            var today = DateTime.Today;

            var todayStandups = _db.Standups
                .Include(s => s.User)
                .Where(s => s.SubmittedAt.Date == today)
                .ToList();

            var allMembers = _db.Users
                .Where(u => u.Role == "Member")
                .ToList();

            var submittedIDs = todayStandups
                .Select(s => s.UserID)
                .ToList();

            var pendingMembers = allMembers
                .Where(u => !submittedIDs.Contains(u.UserID))
                .ToList();

            var managerEmail = _db.Users
                .FirstOrDefault(u => u.Role == "Manager")?.Email;

            if (managerEmail == null)
            {
                TempData["Error"] = "Manager email not found!";
                return RedirectToAction("Dashboard");
            }

            string emailBody = _emailService.BuildReportHtml(
                todayStandups, pendingMembers);

            bool sent = _emailService.SendEmail(managerEmail, emailBody);

            if (sent)
                TempData["Success"] = "Report sent to " + managerEmail + " ✅";
            else
                TempData["Error"] = "Failed to send email. Check Gmail settings!";

            return RedirectToAction("Dashboard");
        }
    }
}