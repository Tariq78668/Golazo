using System;
using System.Linq;
using System.Web.Mvc;
using Golazo.Models;
using Golazo.Services;

namespace Golazo.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact([Bind(Include = "Name,PhoneNo,Message")] ContactUs contact)
        {
            if (!ModelState.IsValid)
            {
                return View(contact);
            }

            db.ContactUs.Add(contact);
            db.SaveChanges();
            TempData["Message"] = "Thank you, we have received your message.";
            return RedirectToAction("Index");
        }

        // The calendar asks for the period it shows. Times are sent as the local time at the stadium.
        public JsonResult GetEvents(DateTimeOffset? start, DateTimeOffset? end)
        {
            var from = start?.DateTime ?? BookingRules.CalendarStart(DateTime.Today);
            var to = end?.DateTime ?? DateTime.MaxValue;

            var bookings = db.Schedulers
                .Where(x => x.EndTime > from && x.StartTime < to)
                .OrderBy(x => x.StartTime)
                .ToList();

            var events = bookings.Select(x => new
            {
                title = x.GroundName,
                start = x.StartTime.ToString("s"),
                end = x.EndTime.ToString("s"),
                url = Url.Action("Details", "Scheduler", new { id = x.Id })
            });
            return Json(events, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
