using System.Linq;
using System.Net;
using System.Web.Mvc;
using Golazo.Models;
using Golazo.Services;
using Microsoft.AspNet.Identity;

namespace Golazo.Controllers
{
    [Authorize]
    public class TeamsController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            ViewBag.TeamsOfOthers = TeamRules.TeamsOfOthers(db.TeamMembers, User.Identity.GetUserId()).ToList();
            return View(db.Teams.ToList());
        }

        public ActionResult Details(int? id)
        {
            return TeamPage(id, toChange: false);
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
            var creator = db.Users.Find(User.Identity.GetUserId());
            if (creator == null)
            {
                return new HttpUnauthorizedResult(); // the account is gone, but the browser still has its login
            }

            // The creator is the first member, because only members can change a team.
            using (var transaction = db.Database.BeginTransaction())
            {
                db.Teams.Add(team);
                db.SaveChanges(); // gives the team its ID
                db.TeamMembers.Add(new TeamMember
                {
                    TeamId = team.ID,
                    TeamName = team.Name,
                    MemberId = creator.Id,
                    MemberEmail = creator.Email
                });
                db.SaveChanges();
                transaction.Commit();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            return TeamPage(id, toChange: true);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name,Description")] Team changes)
        {
            var team = db.Teams.Find(changes.ID);
            if (team == null)
            {
                return HttpNotFound();
            }
            if (!CanChange(team.ID))
            {
                return OnlyForMembers();
            }
            if (!ModelState.IsValid)
            {
                return View(changes);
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
            return TeamPage(id, toChange: true);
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
            if (!CanChange(team.ID))
            {
                return OnlyForMembers();
            }

            // The bookings stay in the calendar, with the name of the team.
            db.TeamMembers.RemoveRange(db.TeamMembers.Where(x => x.TeamId == team.ID));
            db.Teams.Remove(team);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        private ActionResult TeamPage(int? id, bool toChange)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var team = db.Teams.Find(id);
            if (team == null)
            {
                return HttpNotFound();
            }
            var canChange = CanChange(team.ID);
            if (toChange && !canChange)
            {
                return OnlyForMembers();
            }
            ViewBag.CanChange = canChange;
            return View(team);
        }

        private bool CanChange(int teamId)
        {
            return TeamRules.CanChange(db.TeamMembers, teamId, User.Identity.GetUserId());
        }

        private static ActionResult OnlyForMembers()
        {
            return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Only the members of this team can change it.");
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
