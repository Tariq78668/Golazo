using System;

namespace Golazo.Services
{
    /// <summary>The calculations behind a booking, kept apart from the website so they can be tested.</summary>
    public static class BookingRules
    {
        /// <summary>What a team pays together for one booking, in dollars.</summary>
        public const decimal TeamPrice = 30m;

        public static decimal PricePerMember(int memberCount)
        {
            if (memberCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(memberCount), "A team needs at least one member to share the price.");
            }

            // Rounded up to whole cents, so the team never pays too little.
            return Math.Ceiling(TeamPrice / memberCount * 100) / 100;
        }

        /// <summary>The first day the calendar loads when it does not ask for a period: the start of last month.</summary>
        public static DateTime CalendarStart(DateTime today)
        {
            return new DateTime(today.Year, today.Month, 1).AddMonths(-1);
        }
    }
}
