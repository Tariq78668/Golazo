using System.Linq;
using Golazo.Models;

namespace Golazo.Services
{
    /// <summary>Who may change a team and its members.</summary>
    public static class TeamRules
    {
        /// <summary>
        /// The teams this user may not change: they have members, but this user is not one of them.
        /// A team without members is open to everyone, so that someone can add the first one.
        /// </summary>
        public static IQueryable<int> TeamsOfOthers(IQueryable<TeamMember> members, string userId)
        {
            return members
                .GroupBy(x => x.TeamId)
                .Where(team => !team.Any(x => x.MemberId == userId))
                .Select(team => team.Key);
        }

        public static bool CanChange(IQueryable<TeamMember> members, int teamId, string userId)
        {
            return !TeamsOfOthers(members, userId).Contains(teamId);
        }
    }
}
