using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Golazo.Models
{
    /// <summary>What can be changed on an existing booking.</summary>
    public class BookingEditViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Stadium Name")]
        public string GroundName { get; set; }

        [Display(Name = "Booking Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime BookingDate { get; set; }

        [Display(Name = "Start Time")]
        [DataType(DataType.Time)]
        [DisplayFormat(DataFormatString = "{0:HH\\:mm}", ApplyFormatInEditMode = true)]
        public DateTime StartTime { get; set; }

        [Display(Name = "End Time")]
        [DataType(DataType.Time)]
        [DisplayFormat(DataFormatString = "{0:HH\\:mm}", ApplyFormatInEditMode = true)]
        public DateTime EndTime { get; set; }

        /// <summary>The time fields only hold a time, so the date comes from <see cref="BookingDate"/>.</summary>
        public DateTime StartsAt => BookingDate.Date + StartTime.TimeOfDay;

        public DateTime EndsAt => BookingDate.Date + EndTime.TimeOfDay;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndsAt <= StartsAt)
            {
                yield return new ValidationResult("End time should be later than start time.", new[] { nameof(EndTime) });
            }
        }
    }

    /// <summary>A new booking.</summary>
    public class SchedulerViewModel : BookingEditViewModel
    {
        public const string PaidByTeam = "Team";
        public const string PaidBySelf = "Self";

        [Required(ErrorMessage = "Please select a team.")]
        [Display(Name = "Team Name")]
        public int? TeamId { get; set; }

        [Required(ErrorMessage = "Please choose who pays.")]
        [RegularExpression(PaidByTeam + "|" + PaidBySelf, ErrorMessage = "Please choose who pays.")]
        [Display(Name = "Payment by")]
        public string PaidBy { get; set; }
    }
}
