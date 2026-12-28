using System;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Golazo.Models;
using Golazo.Services;

namespace Golazo.Controllers
{
    [Authorize]
    public class SchedulerController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        private readonly BookingMailer mailer = new BookingMailer();

        // The bookings are shown in the calendar on the home page.
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Details(int? id)
        {
            return BookingPage(id);
        }

        public ActionResult Create()
        {
            FillTeams();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "GroundName,BookingDate,StartTime,EndTime,TeamId,PaidBy")] SchedulerViewModel model)
        {
            var team = db.Teams.Find(model.TeamId);
            if (team == null && model.TeamId != null)
            {
                ModelState.AddModelError("TeamId", "This team does not exist any more.");
            }

            var paidByTeam = model.PaidBy == SchedulerViewModel.PaidByTeam;
            Scheduler booking;
            using (var transaction = LockBookings())
            {
                CheckGroundIsFree(model);
                if (!ModelState.IsValid)
                {
                    FillTeams();
                    return View(model);
                }

                booking = new Scheduler
                {
                    GroundName = model.GroundName,
                    StartTime = model.StartsAt,
                    EndTime = model.EndsAt,
                    TeamId = team.ID,
                    TeamName = team.Name,
                    PaidByTeam = paidByTeam,
                    SelfPaid = !paidByTeam
                };
                db.Schedulers.Add(booking);
                db.SaveChanges();
                transaction.Commit();
            }

            TempData["Message"] = "The booking is saved.";
            if (paidByTeam)
            {
                AskTeamToPay(booking);
            }
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var booking = db.Schedulers.Find(id);
            if (booking == null)
            {
                return HttpNotFound();
            }
            return View(new BookingEditViewModel
            {
                Id = booking.Id,
                GroundName = booking.GroundName,
                BookingDate = booking.StartTime.Date,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,GroundName,BookingDate,StartTime,EndTime")] BookingEditViewModel model)
        {
            var booking = db.Schedulers.Find(model.Id);
            if (booking == null)
            {
                return HttpNotFound();
            }

            using (var transaction = LockBookings())
            {
                CheckGroundIsFree(model);
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                booking.GroundName = model.GroundName;
                booking.StartTime = model.StartsAt;
                booking.EndTime = model.EndsAt;
                db.SaveChanges();
                transaction.Commit();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            return BookingPage(id);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var booking = db.Schedulers.Find(id);
            if (booking == null)
            {
                return HttpNotFound();
            }
            db.Schedulers.Remove(booking);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        private ActionResult BookingPage(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var booking = db.Schedulers.Find(id);
            return booking == null ? (ActionResult)HttpNotFound() : View(booking);
        }

        private void FillTeams()
        {
            ViewBag.Teams = db.Teams.OrderBy(x => x.Name).ToList();
        }

        // Bookings are checked and saved one at a time. Otherwise two people who book at the same moment
        // would both find the stadium free. The lock ends together with the transaction.
        private DbContextTransaction LockBookings()
        {
            var transaction = db.Database.BeginTransaction();
            db.Database.ExecuteSqlCommand(
                "DECLARE @result int; " +
                "EXEC @result = sp_getapplock @Resource = 'Golazo.Bookings', @LockMode = 'Exclusive', @LockTimeout = 10000; " +
                "IF @result < 0 THROW 50000, 'The bookings are still locked by another request.', 1;");
            return transaction;
        }

        private void CheckGroundIsFree(BookingEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return;
            }

            var start = model.StartsAt;
            var end = model.EndsAt;
            if (db.Schedulers.Any(x => x.Id != model.Id && x.GroundName == model.GroundName && x.StartTime < end && x.EndTime > start))
            {
                ModelState.AddModelError("StartTime", "This stadium is already booked at that time.");
            }
        }

        // The booking is already saved, so a problem with the mail server must not turn it into an error page.
        private void AskTeamToPay(Scheduler booking)
        {
            var emails = db.TeamMembers
                .Where(x => x.TeamId == booking.TeamId && x.MemberEmail != null)
                .Select(x => x.MemberEmail)
                .Distinct()
                .ToList();
            try
            {
                mailer.AskTeamToPay(booking, emails);
            }
            catch (Exception ex)
            {
                Trace.TraceError("The payment emails for booking {0} could not be sent: {1}", booking.Id, ex);
                TempData["Message"] = "The booking is saved, but the emails to the team could not all be sent.";
            }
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
