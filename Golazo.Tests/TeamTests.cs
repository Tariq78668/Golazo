using System.Linq;
using Golazo.Models;
using Golazo.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Golazo.Tests
{
    [TestClass]
    public class TeamTests
    {
        private static readonly IQueryable<TeamMember> Members = new[]
        {
            new TeamMember { TeamId = 1, MemberId = "ali" },
            new TeamMember { TeamId = 1, MemberId = "sara" },
            new TeamMember { TeamId = 2, MemberId = "sara" }
        }.AsQueryable();

        [TestMethod]
        [DataRow(1, "ali", true)]
        [DataRow(1, "sara", true)]
        [DataRow(2, "ali", false)]
        [DataRow(1, "omar", false)]
        public void Only_members_can_change_a_team(int team, string user, bool expected)
        {
            Assert.AreEqual(expected, TeamRules.CanChange(Members, team, user));
        }

        [TestMethod]
        public void A_team_without_members_is_open_to_everyone()
        {
            Assert.IsTrue(TeamRules.CanChange(Members, 3, "omar"));
        }

        [TestMethod]
        public void Teams_of_others_are_the_ones_without_this_user()
        {
            CollectionAssert.AreEqual(new[] { 2 }, TeamRules.TeamsOfOthers(Members, "ali").ToArray());
            Assert.IsEmpty(TeamRules.TeamsOfOthers(Members, "sara").ToArray());
        }
    }
}
