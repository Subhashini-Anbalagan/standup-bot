using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StandupBot.Data;
using StandupBot.Models;

namespace StandupBot.Controllers
{
    public class StandupController : Controller
    {
        private readonly AppDbContext _db;

        public StandupController(AppDbContext db)
        {
            _db = db;
        }

        // ─── CREATE ────────────────────────────────────────────

        // GET → Show Submit Page
        public IActionResult Submit()
        {
            var userID = HttpContext.Session.GetString("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            int id    = int.Parse(userID);
            var today = DateTime.Today;

            var alreadySubmitted = _db.Standups
                .Any(s => s.UserID == id &&
                     s.SubmittedAt.Date == today);

            if (alreadySubmitted)
                ViewBag.Message = "You have already submitted today's standup!";

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View();
        }

        // POST → Save Standup
        [HttpPost]
        public IActionResult Submit(string yesterday,
                                    string todayPlan,
                                    string blockers)
        {
            var userID = HttpContext.Session.GetString("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            int id    = int.Parse(userID);
            var today = DateTime.Today;

            var alreadySubmitted = _db.Standups
                .Any(s => s.UserID == id &&
                     s.SubmittedAt.Date == today);

            if (alreadySubmitted)
            {
                ViewBag.Message  = "You have already submitted today's standup!";
                ViewBag.UserName = HttpContext.Session.GetString("UserName");
                return View();
            }

            var standup = new Standup
            {
                UserID      = id,
                Yesterday   = yesterday,
                TodayPlan   = todayPlan,
                Blockers    = blockers,
                SubmittedAt = DateTime.Now
            };

            _db.Standups.Add(standup);
            _db.SaveChanges();

            ViewBag.Success  = "Standup submitted successfully! ✅";
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View();
        }

        // ─── READ ──────────────────────────────────────────────

        // GET → Member Standup History
        public IActionResult History()
        {
            var userID = HttpContext.Session.GetString("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            int id = int.Parse(userID);

            var standups = _db.Standups
                .Where(s => s.UserID == id)
                .OrderByDescending(s => s.SubmittedAt)
                .ToList();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(standups);
        }

        // ─── UPDATE ────────────────────────────────────────────

        // GET → Show Edit Page
        public IActionResult Edit(int id)
        {
            var userID = HttpContext.Session.GetString("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            var standup = _db.Standups
                .FirstOrDefault(s => s.StandupID == id);

            if (standup == null)
                return RedirectToAction("History");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(standup);
        }

        // POST → Save Edited Standup
        [HttpPost]
        public IActionResult Edit(int id, string yesterday,
                                  string todayPlan, string blockers)
        {
            var userID = HttpContext.Session.GetString("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            var standup = _db.Standups
                .FirstOrDefault(s => s.StandupID == id);

            if (standup == null)
                return RedirectToAction("History");

            // UPDATE operation
            standup.Yesterday   = yesterday;
            standup.TodayPlan   = todayPlan;
            standup.Blockers    = blockers;

            _db.Standups.Update(standup);
            _db.SaveChanges();

            TempData["Success"] = "Standup updated successfully! ✅";
            return RedirectToAction("History");
        }

        // ─── DELETE ────────────────────────────────────────────

        // GET → Delete Member's Own Standup
        public IActionResult Delete(int id)
        {
            var userID = HttpContext.Session.GetString("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            var standup = _db.Standups
                .FirstOrDefault(s => s.StandupID == id);

            if (standup != null)
            {
                _db.Standups.Remove(standup);
                _db.SaveChanges();
                TempData["Success"] = "Standup deleted successfully!";
            }

            return RedirectToAction("History");
        }
    }
}