using System.Linq;
using System.Net;
using System.Web.Mvc;
using Golazo.Models;

namespace Golazo.Controllers
{
    [Authorize]
    public class TeamMembersController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: TeamMembers/Index/5, where 5 is the team
        public ActionResult Index(int? id)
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
            ViewBag.TeamID = team.ID;
            return View(db.TeamMembers.Where(x => x.TeamId == team.ID).ToList());
        }

        public ActionResult Details(int? id)
        {
            return MemberPage(id);
        }

        // GET: TeamMembers/Create/5, where 5 is the team
        public ActionResult Create(int? id)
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
            FillUsers();
            return View(new TeamMemberViewModel { TeamId = team.ID, TeamName = team.Name });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TeamId,MemberId")] TeamMemberViewModel model)
        {
            var team = db.Teams.Find(model.TeamId);
            if (team == null)
            {
                return HttpNotFound();
            }
            var user = FindNewMember(model);
            if (!ModelState.IsValid)
            {
                model.TeamName = team.Name;
                FillUsers();
                return View(model);
            }

            db.TeamMembers.Add(new TeamMember
            {
                TeamId = team.ID,
                TeamName = team.Name,
                MemberId = user.Id,
                MemberEmail = user.Email
            });
            db.SaveChanges();
            return RedirectToAction("Index", new { id = team.ID });
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var member = db.TeamMembers.Find(id);
            if (member == null)
            {
                return HttpNotFound();
            }
            FillUsers();
            return View(new TeamMemberViewModel
            {
                Id = member.ID,
                TeamId = member.TeamId,
                TeamName = member.TeamName,
                MemberId = member.MemberId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,MemberId")] TeamMemberViewModel model)
        {
            var member = db.TeamMembers.Find(model.Id);
            if (member == null)
            {
                return HttpNotFound();
            }
            model.TeamId = member.TeamId;
            var user = FindNewMember(model);
            if (!ModelState.IsValid)
            {
                model.TeamName = member.TeamName;
                FillUsers();
                return View(model);
            }

            member.MemberId = user.Id;
            member.MemberEmail = user.Email;
            db.SaveChanges();
            return RedirectToAction("Index", new { id = member.TeamId });
        }

        public ActionResult Delete(int? id)
        {
            return MemberPage(id);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var member = db.TeamMembers.Find(id);
            if (member == null)
            {
                return HttpNotFound();
            }
            db.TeamMembers.Remove(member);
            db.SaveChanges();
            return RedirectToAction("Index", new { id = member.TeamId });
        }

        private ActionResult MemberPage(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var member = db.TeamMembers.Find(id);
            return member == null ? (ActionResult)HttpNotFound() : View(member);
        }

        private void FillUsers()
        {
            ViewBag.Users = db.Users.Where(x => x.UserName != User.Identity.Name).OrderBy(x => x.UserName).ToList();
        }

        private ApplicationUser FindNewMember(TeamMemberViewModel model)
        {
            if (string.IsNullOrEmpty(model.MemberId))
            {
                return null; // the model already reports this
            }

            var user = db.Users.Find(model.MemberId);
            if (user == null)
            {
                ModelState.AddModelError("MemberId", "This user does not exist any more.");
            }
            else if (db.TeamMembers.Any(x => x.ID != model.Id && x.TeamId == model.TeamId && x.MemberId == model.MemberId))
            {
                ModelState.AddModelError("MemberId", "This user is already in the team.");
            }
            return user;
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
