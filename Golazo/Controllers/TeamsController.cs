using System.Linq;
using System.Net;
using System.Web.Mvc;
using Golazo.Models;

namespace Golazo.Controllers
{
    [Authorize]
    public class TeamsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            return View(db.Teams.ToList());
        }

        public ActionResult Details(int? id)
        {
            return TeamPage(id);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Name,Description")] Team team)
        {
            if (!ModelState.IsValid)
            {
                return View(team);
            }
            db.Teams.Add(team);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            return TeamPage(id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name,Description")] Team changes)
        {
            if (!ModelState.IsValid)
            {
                return View(changes);
            }
            var team = db.Teams.Find(changes.ID);
            if (team == null)
            {
                return HttpNotFound();
            }

            team.Name = changes.Name;
            team.Description = changes.Description;

            // Members and bookings keep a copy of the team name.
            foreach (var member in db.TeamMembers.Where(x => x.TeamId == team.ID))
            {
                member.TeamName = team.Name;
            }
            foreach (var booking in db.Schedulers.Where(x => x.TeamId == team.ID))
            {
                booking.TeamName = team.Name;
            }
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            return TeamPage(id);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var team = db.Teams.Find(id);
            if (team == null)
            {
                return HttpNotFound();
            }

            // The bookings stay in the calendar, with the name of the team.
            db.TeamMembers.RemoveRange(db.TeamMembers.Where(x => x.TeamId == team.ID));
            db.Teams.Remove(team);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        private ActionResult TeamPage(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var team = db.Teams.Find(id);
            return team == null ? (ActionResult)HttpNotFound() : View(team);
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
