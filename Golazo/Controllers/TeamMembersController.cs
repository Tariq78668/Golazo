using System.Linq;
using System.Net;
using System.Web.Mvc;
using Golazo.Models;
using Golazo.Services;
using Microsoft.AspNet.Identity;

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
            ViewBag.CanChange = CanChange(team.ID);
            return View(db.TeamMembers.Where(x => x.TeamId == team.ID).ToList());
        }

        public ActionResult Details(int? id)
        {
            return MemberPage(id, toChange: false);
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
            if (!CanChange(team.ID))
            {
                return OnlyForMembers();
            }
            var model = new TeamMemberViewModel { TeamId = team.ID, TeamName = team.Name };
            FillUsers(model);
            return View(model);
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
            if (!CanChange(team.ID))
            {
                return OnlyForMembers();
            }
            var user = FindNewMember(model);
            if (!ModelState.IsValid)
            {
                model.TeamName = team.Name;
                FillUsers(model);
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
            if (!CanChange(member.TeamId))
            {
                return OnlyForMembers();
            }
            var model = new TeamMemberViewModel
            {
                Id = member.ID,
                TeamId = member.TeamId,
                TeamName = member.TeamName,
                MemberId = member.MemberId
            };
            FillUsers(model);
            return View(model);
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
            if (!CanChange(member.TeamId))
            {
                return OnlyForMembers();
            }
            model.TeamId = member.TeamId;
            var user = FindNewMember(model);
            if (!ModelState.IsValid)
            {
                model.TeamName = member.TeamName;
                FillUsers(model);
                return View(model);
            }

            member.MemberId = user.Id;
            member.MemberEmail = user.Email;
            db.SaveChanges();
            return RedirectToAction("Index", new { id = member.TeamId });
        }

        public ActionResult Delete(int? id)
        {
            return MemberPage(id, toChange: true);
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
            if (!CanChange(member.TeamId))
            {
                return OnlyForMembers();
            }
            db.TeamMembers.Remove(member);
            db.SaveChanges();
            return RedirectToAction("Index", new { id = member.TeamId });
        }

        private ActionResult MemberPage(int? id, bool toChange)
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
            var canChange = CanChange(member.TeamId);
            if (toChange && !canChange)
            {
                return OnlyForMembers();
            }
            ViewBag.CanChange = canChange;
            return View(member);
        }

        private bool CanChange(int teamId)
        {
            return TeamRules.CanChange(db.TeamMembers, teamId, User.Identity.GetUserId());
        }

        private static ActionResult OnlyForMembers()
        {
            return new HttpStatusCodeResult(HttpStatusCode.Forbidden, "Only the members of this team can change it.");
        }

        // Everyone who is not in the team yet. When a member is edited, that member is in the list too.
        private void FillUsers(TeamMemberViewModel model)
        {
            ViewBag.Users = db.Users
                .Where(user => !db.TeamMembers.Any(x => x.ID != model.Id && x.TeamId == model.TeamId && x.MemberId == user.Id))
                .OrderBy(user => user.UserName)
                .ToList();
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
