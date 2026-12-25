using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Golazo.Models;
using Golazo.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Golazo.Tests
{
    [TestClass]
    public class BookingTests
    {
        [TestMethod]
        [DataRow(2027, 1, 15, 2026, 12)]
        [DataRow(2026, 12, 25, 2026, 11)]
        [DataRow(2026, 3, 31, 2026, 2)]
        public void Calendar_starts_at_the_first_of_last_month(int year, int month, int day, int expectedYear, int expectedMonth)
        {
            var start = BookingRules.CalendarStart(new DateTime(year, month, day, 13, 30, 0));

            Assert.AreEqual(new DateTime(expectedYear, expectedMonth, 1), start);
        }

        [TestMethod]
        [DataRow(1, "30")]
        [DataRow(4, "7.5")]
        [DataRow(7, "4.29")]
        [DataRow(14, "2.15")]
        public void Members_share_the_price(int members, string expected)
        {
            var price = BookingRules.PricePerMember(members);

            Assert.AreEqual(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), price);
            Assert.IsGreaterThanOrEqualTo(BookingRules.TeamPrice, price * members);
        }

        [TestMethod]
        public void A_team_without_members_has_no_price()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BookingRules.PricePerMember(0));
        }

        [TestMethod]
        public void Times_are_moved_to_the_booking_date()
        {
            var booking = ValidBooking();

            Assert.AreEqual(new DateTime(2027, 1, 5, 18, 0, 0), booking.StartsAt);
            Assert.AreEqual(new DateTime(2027, 1, 5, 19, 30, 0), booking.EndsAt);
            Assert.IsEmpty(Errors(booking));
        }

        [TestMethod]
        [DataRow(18, 0)]
        [DataRow(17, 0)]
        public void End_must_be_later_than_start(int endHour, int endMinute)
        {
            var booking = ValidBooking();
            booking.EndTime = DateTime.Today.AddHours(endHour).AddMinutes(endMinute);

            CollectionAssert.AreEqual(new[] { "EndTime" }, Errors(booking));
        }

        [TestMethod]
        public void Stadium_team_and_payer_are_required()
        {
            var booking = ValidBooking();
            booking.GroundName = "";
            booking.TeamId = null;
            booking.PaidBy = "Somebody";

            CollectionAssert.AreEquivalent(new[] { "GroundName", "TeamId", "PaidBy" }, Errors(booking));
        }

        private static SchedulerViewModel ValidBooking()
        {
            return new SchedulerViewModel
            {
                GroundName = "Kuwait Arena",
                TeamId = 1,
                PaidBy = SchedulerViewModel.PaidByTeam,
                BookingDate = new DateTime(2027, 1, 5),
                StartTime = DateTime.Today.AddHours(18),
                EndTime = DateTime.Today.AddHours(19).AddMinutes(30)
            };
        }

        private static List<string> Errors(SchedulerViewModel booking)
        {
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(booking, new ValidationContext(booking), results, validateAllProperties: true);
            return results.SelectMany(x => x.MemberNames).ToList();
        }
    }
}
